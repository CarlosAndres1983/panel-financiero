Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Formulario principal del torpedo: filtros + grilla + CRUD.
''' Usa solo controles nativos de Visual Studio (DataGridView, ComboBox,
''' TextBox, DateTimePicker, NumericUpDown, CheckBox, ErrorProvider).
''' </summary>
Public Class FormClientes

    ' ID del cliente que se esta editando. 0 = registro nuevo.
    Private _idCliente As Integer = 0

    ' Evita que los eventos de la grilla disparen logica mientras se enlazan datos.
    Private _cargando As Boolean = False

    Private ReadOnly _clientes As New ClsClientes()
    Private ReadOnly _catalogos As New ClsCatalogos()

    ' -------------------------------------------------------------------------
    ' ARRANQUE
    ' -------------------------------------------------------------------------
    Private Sub FormClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarGrilla()
        CargarEstados()
        ReiniciarFiltros()
        Buscar()
    End Sub

    ' -------------------------------------------------------------------------
    ' GRILLA: se configuran las columnas a mano, como en FormateaGrillaPropuesta2
    ' -------------------------------------------------------------------------
    Private Sub ConfigurarGrilla()
        With Dgv_Clientes
            .AutoGenerateColumns = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .MultiSelect = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .RowHeadersVisible = False
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.Fixed3D
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            .Columns.Clear()

            ' Columna de seleccion: equivale al CHK_ENVIAR del C1TrueDBGrid.
            Dim colSel As New DataGridViewCheckBoxColumn()
            colSel.Name = "SEL"
            colSel.DataPropertyName = "SEL"
            colSel.HeaderText = ""
            colSel.Width = 30
            colSel.ReadOnly = False
            colSel.Frozen = True
            .Columns.Add(colSel)

            ' El ID se carga pero no se muestra: sirve para guardar/eliminar.
            AgregarColumnaTexto("IdCliente", "ID", 50,
                                DataGridViewContentAlignment.MiddleRight, False, True)
            AgregarColumnaTexto("Rut", "RUT", 90,
                                DataGridViewContentAlignment.MiddleLeft, True, True)
            AgregarColumnaTexto("Nombre", "Nombre", 160,
                                DataGridViewContentAlignment.MiddleLeft, True, True)
            AgregarColumnaTexto("Email", "Email", 150,
                                DataGridViewContentAlignment.MiddleLeft, True, True)
            ' Oculta: no se muestra, pero el detalle la necesita al seleccionar una fila.
            AgregarColumnaTexto("Telefono", "Telefono", 100,
                                DataGridViewContentAlignment.MiddleLeft, False, True)
            AgregarColumnaTexto("DescEstado", "Estado", 85,
                                DataGridViewContentAlignment.MiddleLeft, True, True)
            AgregarColumnaTexto("FechaIngreso", "Ingreso", 82,
                                DataGridViewContentAlignment.MiddleCenter, True, True, "dd-MM-yyyy")
            AgregarColumnaTexto("MontoCredito", "Monto", 95,
                                DataGridViewContentAlignment.MiddleRight, True, True, "N0")

            Dim colActivo As New DataGridViewCheckBoxColumn()
            colActivo.Name = "Activo"
            colActivo.DataPropertyName = "Activo"
            colActivo.HeaderText = "Activo"
            colActivo.Width = 50
            colActivo.ReadOnly = True
            .Columns.Add(colActivo)
        End With
    End Sub

    ' Ayuda a no repetir 12 lineas por columna.
    Private Sub AgregarColumnaTexto(nombre As String,
                                    titulo As String,
                                    ancho As Integer,
                                    alineacion As DataGridViewContentAlignment,
                                    visible As Boolean,
                                    soloLectura As Boolean,
                                    Optional formato As String = "")
        Dim col As New DataGridViewTextBoxColumn()
        col.Name = nombre
        col.DataPropertyName = nombre
        col.HeaderText = titulo
        col.Width = ancho
        col.Visible = visible
        col.ReadOnly = soloLectura
        col.DefaultCellStyle.Alignment = alineacion
        If formato.Length > 0 Then
            col.DefaultCellStyle.Format = formato
        End If
        Dgv_Clientes.Columns.Add(col)
    End Sub

    ' -------------------------------------------------------------------------
    ' COMBOS
    ' -------------------------------------------------------------------------
    Private Sub CargarEstados()
        Dim mensaje As String = String.Empty
        Dim dtBase As DataTable = _catalogos.Estado_Listar(mensaje)

        If dtBase Is Nothing Then
            MostrarMensaje("No se pudieron cargar los estados: " & mensaje, True)
            Return
        End If

        ' Combo del filtro: se agrega una fila "(Todos)" con IdEstado = 0.
        Dim dtFiltro As DataTable = dtBase.Copy()
        Dim filaTodos As DataRow = dtFiltro.NewRow()
        filaTodos("IdEstado") = 0
        filaTodos("Codigo") = "TOD"
        filaTodos("Descripcion") = "(Todos)"
        dtFiltro.Rows.InsertAt(filaTodos, 0)
        dtFiltro.AcceptChanges()

        Cmb_EstadoFiltro.DataSource = dtFiltro
        Cmb_EstadoFiltro.DisplayMember = "Descripcion"
        Cmb_EstadoFiltro.ValueMember = "IdEstado"
        Cmb_EstadoFiltro.SelectedIndex = 0

        ' Combo del detalle: sin "(Todos)".
        Dim dtDetalle As DataTable = dtBase.Copy()
        Cmb_EstadoCliente.DataSource = dtDetalle
        Cmb_EstadoCliente.DisplayMember = "Descripcion"
        Cmb_EstadoCliente.ValueMember = "IdEstado"
        Cmb_EstadoCliente.SelectedIndex = -1
    End Sub

    ' -------------------------------------------------------------------------
    ' BUSCAR
    ' -------------------------------------------------------------------------
    Private Sub Btn_Buscar_Click(sender As Object, e As EventArgs) Handles Btn_Buscar.Click
        Buscar()
    End Sub

    Private Sub Buscar()
        If Dtp_Desde.Value.Date > Dtp_Hasta.Value.Date Then
            MostrarMensaje("La fecha 'Desde' no puede ser mayor que 'Hasta'.", True)
            Dtp_Desde.Focus()
            Return
        End If

        Dim idEstado As Integer? = Nothing
        If Cmb_EstadoFiltro.SelectedIndex > 0 Then
            idEstado = Convert.ToInt32(Cmb_EstadoFiltro.SelectedValue)
        End If

        Dim mensaje As String = String.Empty
        Dim ds As DataSet = _clientes.Cliente_Consultar(Nothing,
                                                        Txt_Texto.Text,
                                                        idEstado,
                                                        Dtp_Desde.Value.Date,
                                                        Dtp_Hasta.Value.Date,
                                                        Chk_SoloActivos.Checked,
                                                        mensaje)

        If ds Is Nothing Then
            MostrarMensaje(mensaje, True)
            Return
        End If

        Dim dt As DataTable = ds.Tables("CLIENTES")
        AgregarColumnaSeleccion(dt)

        _cargando = True
        Try
            Dgv_Clientes.DataSource = dt
        Finally
            _cargando = False
        End Try

        Dgv_Clientes.ClearSelection()

        If Dgv_Clientes.Rows.Count > 0 Then
            Dgv_Clientes.CurrentCell = Dgv_Clientes.Rows(0).Cells("Rut")
            Dgv_Clientes.Rows(0).Selected = True
            MostrarClienteActual()
        Else
            LimpiarDetalle()
        End If

        Lbl_Total.Text = "Registros: " & dt.Rows.Count.ToString("N0")
        MostrarMensaje("Consulta ejecutada.", False)
    End Sub

    ' Agrega la columna SEL a la tabla, igual que se hacia con CHK_ENVIAR.
    Private Sub AgregarColumnaSeleccion(dt As DataTable)
        If Not dt.Columns.Contains("SEL") Then
            Dim col As DataColumn = dt.Columns.Add("SEL", GetType(Boolean))
            col.DefaultValue = False
            col.SetOrdinal(0)
        End If

        For Each fila As DataRow In dt.Rows
            fila("SEL") = False
        Next
    End Sub

    ' -------------------------------------------------------------------------
    ' SELECCION EN LA GRILLA -> DETALLE
    ' -------------------------------------------------------------------------
    Private Sub Dgv_Clientes_SelectionChanged(sender As Object, e As EventArgs) Handles Dgv_Clientes.SelectionChanged
        If _cargando Then Return
        If Dgv_Clientes.CurrentRow Is Nothing Then Return
        MostrarClienteActual()
    End Sub

    Private Sub MostrarClienteActual()
        Dim fila As DataGridViewRow = Dgv_Clientes.CurrentRow
        If fila Is Nothing Then Return

        _idCliente = Convert.ToInt32(fila.Cells("IdCliente").Value)

        Txt_Rut.Text = TextoDe(fila.Cells("Rut").Value)
        Txt_Nombre.Text = TextoDe(fila.Cells("Nombre").Value)
        Txt_Email.Text = TextoDe(fila.Cells("Email").Value)
        Txt_Telefono.Text = TextoDe(fila.Cells("Telefono").Value)
        Cmb_EstadoCliente.SelectedValue = Convert.ToInt32(fila.Cells("IdEstado").Value)
        Dtp_FechaIngreso.Value = FechaDe(fila.Cells("FechaIngreso").Value, DateTime.Today)
        Num_Monto.Value = DecimalDe(fila.Cells("MontoCredito").Value, 0D)
        Chk_Activo.Checked = BoolDe(fila.Cells("Activo").Value, False)

        Erp_Datos.Clear()
    End Sub

    ' -------------------------------------------------------------------------
    ' NUEVO / GUARDAR / ELIMINAR
    ' -------------------------------------------------------------------------
    Private Sub Btn_Nuevo_Click(sender As Object, e As EventArgs) Handles Btn_Nuevo.Click
        DeseleccionarGrilla()
        LimpiarDetalle()
        Txt_Rut.Focus()
        MostrarMensaje("Complete los datos y presione Guardar.", False)
    End Sub

    Private Sub Btn_Guardar_Click(sender As Object, e As EventArgs) Handles Btn_Guardar.Click
        If Not ValidarDatos() Then Return

        Dim mensaje As String = String.Empty
        Dim idEstado As Integer = Convert.ToInt32(Cmb_EstadoCliente.SelectedValue)
        Dim eraNuevo As Boolean = (_idCliente = 0)

        Dim id As Integer = _clientes.Cliente_Guardar(_idCliente,
                                                      Txt_Rut.Text,
                                                      Txt_Nombre.Text,
                                                      Txt_Email.Text,
                                                      Txt_Telefono.Text,
                                                      idEstado,
                                                      Dtp_FechaIngreso.Value.Date,
                                                      Num_Monto.Value,
                                                      Chk_Activo.Checked,
                                                      mensaje)

        If id <= 0 Then
            MostrarMensaje(mensaje, True)
            Return
        End If

        Buscar()
        SeleccionarFila(id)

        If eraNuevo Then
            MostrarMensaje("Cliente creado con ID " & id.ToString() & ".", False)
        Else
            MostrarMensaje("Cliente actualizado (ID " & id.ToString() & ").", False)
        End If
    End Sub

    Private Sub Btn_Eliminar_Click(sender As Object, e As EventArgs) Handles Btn_Eliminar.Click
        If _idCliente <= 0 Then
            MostrarMensaje("Seleccione un cliente de la grilla.", True)
            Return
        End If

        Dim respuesta As DialogResult = MessageBox.Show(
            "¿Eliminar el cliente '" & Txt_Nombre.Text.Trim() & "'?",
            "Confirmar eliminacion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2)

        If respuesta <> DialogResult.Yes Then Return

        Dim mensaje As String = String.Empty
        If Not _clientes.Cliente_Eliminar(_idCliente, mensaje) Then
            MostrarMensaje(mensaje, True)
            Return
        End If

        Buscar()
        MostrarMensaje("Cliente eliminado.", False)
    End Sub

    Private Function ValidarDatos() As Boolean
        Erp_Datos.Clear()

        If String.IsNullOrWhiteSpace(Txt_Rut.Text) Then
            Erp_Datos.SetError(Txt_Rut, "El RUT es obligatorio.")
            Txt_Rut.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(Txt_Nombre.Text) Then
            Erp_Datos.SetError(Txt_Nombre, "El nombre es obligatorio.")
            Txt_Nombre.Focus()
            Return False
        End If

        If Cmb_EstadoCliente.SelectedIndex < 0 Then
            Erp_Datos.SetError(Cmb_EstadoCliente, "Seleccione un estado.")
            Cmb_EstadoCliente.Focus()
            Return False
        End If

        Dim correo As String = Txt_Email.Text.Trim()
        If correo.Length > 0 AndAlso Not (correo.Contains("@") AndAlso correo.Contains(".")) Then
            Erp_Datos.SetError(Txt_Email, "El correo no parece valido.")
            Txt_Email.Focus()
            Return False
        End If

        Return True
    End Function

    ' -------------------------------------------------------------------------
    ' APOYO
    ' -------------------------------------------------------------------------
    Private Sub ReiniciarFiltros()
        Txt_Texto.Clear()
        Cmb_EstadoFiltro.SelectedIndex = 0
        Chk_SoloActivos.Checked = False

        Dim hoy As Date = DateTime.Today
        Dtp_Desde.Value = hoy.AddDays(-30)
        Dtp_Hasta.Value = hoy
    End Sub

    Private Sub Btn_Limpiar_Click(sender As Object, e As EventArgs) Handles Btn_Limpiar.Click
        ReiniciarFiltros()
        Buscar()
        Txt_Texto.Focus()
    End Sub

    Private Sub DeseleccionarGrilla()
        _cargando = True
        Try
            Dgv_Clientes.ClearSelection()
            Dgv_Clientes.CurrentCell = Nothing
        Finally
            _cargando = False
        End Try
    End Sub

    Private Sub LimpiarDetalle()
        _idCliente = 0
        Txt_Rut.Clear()
        Txt_Nombre.Clear()
        Txt_Email.Clear()
        Txt_Telefono.Clear()
        Cmb_EstadoCliente.SelectedIndex = -1
        Dtp_FechaIngreso.Value = DateTime.Today
        Num_Monto.Value = 0D
        Chk_Activo.Checked = True
        Erp_Datos.Clear()
    End Sub

    Private Sub SeleccionarFila(id As Integer)
        For Each fila As DataGridViewRow In Dgv_Clientes.Rows
            If Convert.ToInt32(fila.Cells("IdCliente").Value) = id Then
                fila.Selected = True
                Dgv_Clientes.CurrentCell = fila.Cells("Rut")
                Return
            End If
        Next
    End Sub

    Private Sub MostrarMensaje(texto As String, esError As Boolean)
        Lbl_Mensaje.Text = texto
        Lbl_Mensaje.ForeColor = If(esError, Color.Firebrick, Color.ForestGreen)
    End Sub

    Private Sub Txt_Texto_KeyDown(sender As Object, e As KeyEventArgs) Handles Txt_Texto.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Buscar()
        End If
    End Sub

    ' -------------------------------------------------------------------------
    ' EVENTOS DE LA GRILLA (checkbox y formato condicional)
    ' -------------------------------------------------------------------------
    Private Sub Dgv_Clientes_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles Dgv_Clientes.CurrentCellDirtyStateChanged
        If Dgv_Clientes.IsCurrentCellDirty AndAlso TypeOf Dgv_Clientes.CurrentCell Is DataGridViewCheckBoxCell Then
            ' Confirma el check en el acto, sin esperar a salir de la celda.
            Dgv_Clientes.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Sub Dgv_Clientes_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles Dgv_Clientes.CellValueChanged
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If Dgv_Clientes.Columns(e.ColumnIndex).Name = "SEL" Then
            ActualizarMarcados()
        End If
    End Sub

    Private Sub ActualizarMarcados()
        Dim marcados As Integer = 0
        For Each fila As DataGridViewRow In Dgv_Clientes.Rows
            If BoolDe(fila.Cells("SEL").Value, False) Then
                marcados += 1
            End If
        Next

        Lbl_Total.Text = "Registros: " & Dgv_Clientes.Rows.Count.ToString("N0") &
                         "  |  Marcados: " & marcados.ToString("N0")
    End Sub

    Private Sub Dgv_Clientes_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles Dgv_Clientes.CellFormatting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If Dgv_Clientes.Columns(e.ColumnIndex).Name = "MontoCredito" Then
            Dim monto As Decimal = DecimalDe(e.Value, 0D)
            e.CellStyle.ForeColor = If(monto >= 2000000D, Color.DarkGreen, Color.Black)
        End If
    End Sub

    Private Sub Btn_Ejemplos_Click(sender As Object, e As EventArgs) Handles Btn_Ejemplos.Click
        Using f As New FormControles()
            f.ShowDialog(Me)
        End Using
    End Sub

End Class
