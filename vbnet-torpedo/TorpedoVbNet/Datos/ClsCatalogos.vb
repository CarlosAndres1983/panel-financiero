Option Strict On
Option Explicit On

Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Catalogos que llenan los ComboBox (estados, tipos, monedas, etc.).
''' </summary>
Public Class ClsCatalogos

    ''' <summary>
    ''' Devuelve IdEstado, Codigo y Descripcion.
    ''' Si falla, devuelve Nothing y deja el detalle en pMensaje.
    ''' </summary>
    Public Function Estado_Listar(ByRef pMensaje As String) As DataTable

        Dim dt As New DataTable()

        Try
            Using cn As New ClsConexion()
                cn.Abrir()

                Using cmd As New SqlCommand("dbo.Rcp_Estado_Listar", cn.Conexion)
                    cmd.CommandType = CommandType.StoredProcedure

                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using
            End Using

            pMensaje = "OK"
            Return dt

        Catch ex As Exception
            pMensaje = ex.Message
            Return Nothing
        End Try
    End Function

End Class
