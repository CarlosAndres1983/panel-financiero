Option Strict On
Option Explicit On

Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Acceso a datos de Cliente.
''' Es la traduccion del patron usado en sistemas grandes de escritorio:
'''   Formulario -> ClsClientes -> ClsConexion -> Procedimiento almacenado -> DataSet
''' </summary>
''' <remarks>
''' Todos los metodos devuelven un mensaje por referencia (ByRef pMensaje)
''' para que el formulario muestre "OK" o el error sin envolver todo en Try.
''' Los comandos usan parametros: nunca se concatena texto del usuario.
''' </remarks>
Public Class ClsClientes

    ' ---------------------------------------------------------------------
    ' CONSULTAR (procedimiento almacenado -> DataSet)
    ' ---------------------------------------------------------------------
    Public Function Cliente_Consultar(pIdCliente As Integer?,
                                      pTexto As String,
                                      pIdEstado As Integer?,
                                      pFechaDesde As Date?,
                                      pFechaHasta As Date?,
                                      pSoloActivos As Boolean,
                                      ByRef pMensaje As String) As DataSet

        Dim ds As New DataSet()

        Try
            Using cn As New ClsConexion()
                cn.Abrir()

                Using cmd As New SqlCommand("dbo.Rcp_Cliente_Consultar", cn.Conexion)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.CommandTimeout = 30

                    ' Parametros con tipo y tamano explicitos.
                    ' AddWithValue funciona, pero puede mandar un tipo distinto y
                    ' arruinar un indice. Mejor declarar el tipo.
                    cmd.Parameters.Add("@pIdCliente", SqlDbType.Int).Value = EnteroONulo(pIdCliente)
                    cmd.Parameters.Add("@pTexto", SqlDbType.VarChar, 100).Value = TextoONulo(pTexto)
                    cmd.Parameters.Add("@pIdEstado", SqlDbType.Int).Value = EnteroONulo(pIdEstado)
                    cmd.Parameters.Add("@pFechaDesde", SqlDbType.Date).Value = FechaONulo(pFechaDesde)
                    cmd.Parameters.Add("@pFechaHasta", SqlDbType.Date).Value = FechaONulo(pFechaHasta)
                    cmd.Parameters.Add("@pSoloActivos", SqlDbType.Bit).Value = If(pSoloActivos, 1, 0)

                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(ds, "CLIENTES")
                    End Using
                End Using
            End Using

            pMensaje = "OK"
            Return ds

        Catch ex As SqlException
            pMensaje = "Error de SQL: " & ex.Message
            Return Nothing

        Catch ex As Exception
            pMensaje = "Error: " & ex.Message
            Return Nothing
        End Try
    End Function

    ' ---------------------------------------------------------------------
    ' CONSULTAR (SQL directo parametrizado -> DataTable)
    ' ---------------------------------------------------------------------
    ' El mismo resultado que el SP, pero con SELECT escrito en VB.
    ' Sirve si en la prueba piden "sin procedimientos almacenados".
    Public Function Cliente_Consultar_SinSp(pTexto As String,
                                            ByRef pMensaje As String) As DataTable

        Dim dt As New DataTable()

        Const sql As String =
            "SELECT c.IdCliente, c.Rut, c.Nombre, c.Email, c.Telefono, " &
            "       c.IdEstado, e.Descripcion AS DescEstado, c.FechaIngreso, " &
            "       c.MontoCredito, c.Activo " &
            "FROM dbo.Cliente AS c " &
            "INNER JOIN dbo.Estado AS e ON e.IdEstado = c.IdEstado " &
            "WHERE (@pTexto IS NULL " &
            "       OR c.Rut LIKE '%' + @pTexto + '%' " &
            "       OR c.Nombre LIKE '%' + @pTexto + '%') " &
            "ORDER BY c.Nombre;"

        Try
            Using cn As New ClsConexion()
                cn.Abrir()

                Using cmd As New SqlCommand(sql, cn.Conexion)
                    cmd.CommandType = CommandType.Text
                    cmd.Parameters.Add("@pTexto", SqlDbType.VarChar, 100).Value = TextoONulo(pTexto)

                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using
            End Using

            pMensaje = "OK"
            Return dt

        Catch ex As Exception
            pMensaje = "Error: " & ex.Message
            Return Nothing
        End Try
    End Function

    ' ---------------------------------------------------------------------
    ' GUARDAR (insertar o actualizar)
    ' ---------------------------------------------------------------------
    ' Devuelve el ID del cliente guardado. 0 significa error.
    Public Function Cliente_Guardar(pIdCliente As Integer,
                                    pRut As String,
                                    pNombre As String,
                                    pEmail As String,
                                    pTelefono As String,
                                    pIdEstado As Integer,
                                    pFechaIngreso As Date,
                                    pMontoCredito As Decimal,
                                    pActivo As Boolean,
                                    ByRef pMensaje As String) As Integer

        Try
            Using cn As New ClsConexion()
                cn.Abrir()

                Using cmd As New SqlCommand("dbo.Rcp_Cliente_Guardar", cn.Conexion)
                    cmd.CommandType = CommandType.StoredProcedure

                    cmd.Parameters.Add("@pIdCliente", SqlDbType.Int).Value = pIdCliente
                    cmd.Parameters.Add("@pRut", SqlDbType.VarChar, 12).Value = pRut.Trim()
                    cmd.Parameters.Add("@pNombre", SqlDbType.VarChar, 100).Value = pNombre.Trim()
                    cmd.Parameters.Add("@pEmail", SqlDbType.VarChar, 100).Value = TextoONulo(pEmail)
                    cmd.Parameters.Add("@pTelefono", SqlDbType.VarChar, 30).Value = TextoONulo(pTelefono)
                    cmd.Parameters.Add("@pIdEstado", SqlDbType.Int).Value = pIdEstado
                    cmd.Parameters.Add("@pFechaIngreso", SqlDbType.Date).Value = pFechaIngreso.Date

                    Dim pm As SqlParameter = cmd.Parameters.Add("@pMontoCredito", SqlDbType.Decimal)
                    pm.Precision = 18
                    pm.Scale = 2
                    pm.Value = pMontoCredito

                    cmd.Parameters.Add("@pActivo", SqlDbType.Bit).Value = pActivo

                    ' El SP termina con SELECT @pIdCliente. ExecuteScalar trae ese valor.
                    Dim resultado As Object = cmd.ExecuteScalar()

                    pMensaje = "OK"
                    Return Convert.ToInt32(resultado)
                End Using
            End Using

        Catch ex As SqlException
            pMensaje = TraducirErrorSql(ex)
            Return 0

        Catch ex As Exception
            pMensaje = "Error: " & ex.Message
            Return 0
        End Try
    End Function

    ' ---------------------------------------------------------------------
    ' ELIMINAR
    ' ---------------------------------------------------------------------
    Public Function Cliente_Eliminar(pIdCliente As Integer,
                                     ByRef pMensaje As String) As Boolean

        Try
            Using cn As New ClsConexion()
                cn.Abrir()

                Using cmd As New SqlCommand("dbo.Rcp_Cliente_Eliminar", cn.Conexion)
                    cmd.CommandType = CommandType.StoredProcedure

                    cmd.Parameters.Add("@pIdCliente", SqlDbType.Int).Value = pIdCliente

                    ' Parametro OUTPUT: con SET NOCOUNT ON, ExecuteNonQuery devuelve -1.
                    Dim filas As New SqlParameter("@pFilasAfectadas", SqlDbType.Int)
                    filas.Direction = ParameterDirection.Output
                    cmd.Parameters.Add(filas)

                    cmd.ExecuteNonQuery()

                    Dim afectadas As Integer = Convert.ToInt32(filas.Value)
                    If afectadas = 0 Then
                        pMensaje = "El cliente ya no existe."
                        Return False
                    End If

                    pMensaje = "OK"
                    Return True
                End Using
            End Using

        Catch ex As SqlException
            pMensaje = TraducirErrorSql(ex)
            Return False

        Catch ex As Exception
            pMensaje = "Error: " & ex.Message
            Return False
        End Try
    End Function

    ' ---------------------------------------------------------------------
    ' Traduce errores de SQL a mensajes para el usuario.
    ' ---------------------------------------------------------------------
    Private Function TraducirErrorSql(ex As SqlException) As String
        Select Case ex.Number
            Case 2601, 2627
                Return "Ya existe un cliente con ese RUT."
            Case 547
                Return "El registro tiene datos relacionados y no se puede eliminar."
            Case 50001
                Return "El cliente ya no existe. Vuelva a buscar."
            Case 50002
                Return "Faltan datos obligatorios."
            Case 50003
                Return "El estado seleccionado no existe."
            Case Else
                Return "Error de SQL (" & ex.Number.ToString() & "): " & ex.Message
        End Select
    End Function

End Class
