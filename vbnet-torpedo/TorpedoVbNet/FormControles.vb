Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Catalogo vivo de controles nativos: ComboBox, TextBox, MaskedTextBox,
''' RadioButton, CheckBox, ErrorProvider, DataGridView con columna combo
''' y MessageBox. Todo sin ComponentOne ni librerias externas.
''' </summary>
Public Class FormControles

    Private ReadOnly _catalogos As New ClsCatalogos()

    ''' <summary>Objeto simple para llenar un ComboBox sin DataTable.</summary>
    Private Class TipoDocumento
        Public Property Codigo As String = String.Empty
        Public Property Nombre As String = String.Empty

        Public Overrides Function ToString() As String
            Return Nombre
        End Function
    End Class

    Private Sub FormControles_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarComboEstados()
        CargarComboManual()
        CargarGrillaConCombo()

        Rb_Persona.Checked = True
        Chk_Acepta.Checked = False

        Lbl_ComboSeleccion.Text = "Sin seleccion"
        Lbl_ManualSeleccion.Text = "Sin seleccion"
        Lbl_Resumen.Text = "Escriba en los campos para ver el resumen."
        Lbl_MensajeBox.Text = String.Empty

        ActualizarSeleccion()
    End Sub

    ' -------------------------------------------------------------------------
    ' COMBO ENLAZADO A UNA TABLA
    ' -------------------------------------------------------------------------
    Private Sub CargarComboEstados()
        Dim mensaje As String = String.Empty
        Dim dt As DataTable = _catalogos.Estado_Listar(mensaje)

        If dt Is Nothing Then
            Lbl_ComboSeleccion.Text = "No se pudieron cargar los estados: " & mensaje
            Return
        End If

        Cmb_Estados.DataSource = dt
        Cmb_Estados.DisplayMember = "Descripcion"   ' lo que ve el usuario
        Cmb_Estados.ValueMember = "IdEstado"        ' lo que se guarda en la BD
        Cmb_Estados.SelectedIndex = -1
    End Sub

    Private Sub Cmb_Estados_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmb_Estados.SelectedIndexChanged
        If Cmb_Estados.SelectedIndex < 0 Then
            Lbl_ComboSeleccion.Text = "Sin seleccion"
            Return
        End If

        Lbl_ComboSeleccion.Text = "Texto: " & Cmb_Estados.Text &
                                  "   |   SelectedValue (IdEstado): " &
                                  Convert.ToString(Cmb_Estados.SelectedValue)
    End Sub

    ' -------------------------------------------------------------------------
    ' COMBO CON OBJETOS (sin DataTable)
    ' -------------------------------------------------------------------------
    Private Sub CargarComboManual()
        Cmb_Manual.Items.Clear()
        Cmb_Manual.Items.Add(New TipoDocumento With {.Codigo = "FAC", .Nombre = "Factura"})
        Cmb_Manual.Items.Add(New TipoDocumento With {.Codigo = "BOL", .Nombre = "Boleta"})
        Cmb_Manual.Items.Add(New TipoDocumento With {.Codigo = "NCR", .Nombre = "Nota de credito"})
        Cmb_Manual.SelectedIndex = -1
    End Sub

    Private Sub Cmb_Manual_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmb_Manual.SelectedIndexChanged
        Dim doc As TipoDocumento = TryCast(Cmb_Manual.SelectedItem, TipoDocumento)

        If doc Is Nothing Then
            Lbl_ManualSeleccion.Text = "Sin seleccion"
        Else
            Lbl_ManualSeleccion.Text = "Codigo: " & doc.Codigo & "   |   Nombre: " & doc.Nombre
        End If
    End Sub

    ' -------------------------------------------------------------------------
    ' TEXTBOX: solo numeros, mayusculas, validacion
    ' -------------------------------------------------------------------------
    Private Sub Txt_SoloNumeros_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Txt_SoloNumeros.KeyPress
        ' Se permiten digitos y teclas de control (Backspace, Delete, Tab).
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub Txt_Rut_Leave(sender As Object, e As EventArgs) Handles Txt_Rut.Leave
        Txt_Rut.Text = Txt_Rut.Text.Trim().ToUpperInvariant()
    End Sub

    Private Sub Txt_Email_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Txt_Email.Validating
        Dim correo As String = Txt_Email.Text.Trim()

        If correo.Length > 0 AndAlso Not (correo.Contains("@") AndAlso correo.Contains(".")) Then
            Erp_Controles.SetError(Txt_Email, "El correo no parece valido.")
        Else
            Erp_Controles.SetError(Txt_Email, String.Empty)
        End If
    End Sub

    Private Sub Campos_TextChanged(sender As Object, e As EventArgs) Handles Txt_SoloNumeros.TextChanged,
                                                                             Txt_Rut.TextChanged,
                                                                             Txt_Email.TextChanged,
                                                                             Msk_Telefono.TextChanged

        Lbl_Resumen.Text = "Numero: " & Txt_SoloNumeros.Text.Trim() &
                           "   |   RUT: " & Txt_Rut.Text.Trim() &
                           "   |   Email: " & Txt_Email.Text.Trim() &
                           "   |   Fono: " & Msk_Telefono.Text.Trim()
    End Sub

    ' -------------------------------------------------------------------------
    ' RADIOBUTTON + CHECKBOX
    ' -------------------------------------------------------------------------
    Private Sub TipoCliente_CheckedChanged(sender As Object, e As EventArgs) Handles Rb_Persona.CheckedChanged,
                                                                                    Rb_Empresa.CheckedChanged,
                                                                                    Rb_Pyme.CheckedChanged
        ActualizarSeleccion()
    End Sub

    Private Sub Chk_Acepta_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Acepta.CheckedChanged
        ActualizarSeleccion()
    End Sub

    Private Sub ActualizarSeleccion()
        Dim tipo As String = "Sin tipo"

        If Rb_Persona.Checked Then
            tipo = "Persona"
        ElseIf Rb_Empresa.Checked Then
            tipo = "Empresa"
        ElseIf Rb_Pyme.Checked Then
            tipo = "Pyme"
        End If

        Lbl_Seleccion.Text = "Tipo de cliente: " & tipo &
                             "   |   Acepta terminos: " & If(Chk_Acepta.Checked, "SI", "NO")
    End Sub

    ' -------------------------------------------------------------------------
    ' GRILLA CON COLUMNA COMBOBOX
    ' -------------------------------------------------------------------------
    Private Sub CargarGrillaConCombo()
        Dim mensaje As String = String.Empty
        Dim dtEstados As DataTable = _catalogos.Estado_Listar(mensaje)

        If dtEstados Is Nothing Then
            Lbl_Grilla.Text = "No se pudieron cargar los estados: " & mensaje
            Return
        End If

        ' Tabla en memoria: en una prueba real vendria de SQL Server.
        Dim dt As New DataTable("PERSONAS")
        dt.Columns.Add("Nombre", GetType(String))
        dt.Columns.Add("IdEstado", GetType(Integer))
        dt.Rows.Add("Ana Perez", 1)
        dt.Rows.Add("Bruno Diaz", 2)
        dt.Rows.Add("Carla Fuentes", 3)

        With Dgv_Estados
            .AutoGenerateColumns = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .BackgroundColor = Color.White
            .Columns.Clear()
        End With

        Dim colNombre As New DataGridViewTextBoxColumn()
        colNombre.Name = "Nombre"
        colNombre.DataPropertyName = "Nombre"
        colNombre.HeaderText = "Nombre"
        colNombre.Width = 180
        Dgv_Estados.Columns.Add(colNombre)

        ' La clave: DataSource + DisplayMember + ValueMember de la columna.
        Dim colEstado As New DataGridViewComboBoxColumn()
        colEstado.Name = "IdEstado"
        colEstado.DataPropertyName = "IdEstado"
        colEstado.HeaderText = "Estado"
        colEstado.Width = 160
        colEstado.DataSource = dtEstados
        colEstado.DisplayMember = "Descripcion"
        colEstado.ValueMember = "IdEstado"
        colEstado.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
        Dgv_Estados.Columns.Add(colEstado)

        Dgv_Estados.DataSource = dt
        Lbl_Grilla.Text = "Edite el combo de la grilla. Filas: " & dt.Rows.Count.ToString()
    End Sub

    Private Sub Dgv_Estados_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles Dgv_Estados.DataError
        ' Sin esto, un valor que no existe en el combo rompe la aplicacion.
        e.ThrowException = False
        Lbl_Grilla.Text = "Valor no valido en la grilla: " & e.Exception.Message
    End Sub

    Private Sub Dgv_Estados_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles Dgv_Estados.CellValueChanged
        If e.RowIndex < 0 Then Return

        Dim fila As DataGridViewRow = Dgv_Estados.Rows(e.RowIndex)
        Lbl_Grilla.Text = "Fila " & (e.RowIndex + 1).ToString() &
                          ": " & TextoDe(fila.Cells("Nombre").Value) &
                          " - IdEstado " & TextoDe(fila.Cells("IdEstado").Value)
    End Sub

    ' -------------------------------------------------------------------------
    ' MESSAGEBOX
    ' -------------------------------------------------------------------------
    Private Sub Btn_MsgInfo_Click(sender As Object, e As EventArgs) Handles Btn_MsgInfo.Click
        MessageBox.Show("Operacion realizada correctamente.",
                        "Informacion",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)
    End Sub

    Private Sub Btn_MsgConfirmar_Click(sender As Object, e As EventArgs) Handles Btn_MsgConfirmar.Click
        Dim respuesta As DialogResult = MessageBox.Show("¿Confirma la operacion?",
                                                        "Confirmar",
                                                        MessageBoxButtons.YesNo,
                                                        MessageBoxIcon.Question,
                                                        MessageBoxDefaultButton.Button2)
        Lbl_MensajeBox.Text = "Respuesta: " & respuesta.ToString()
    End Sub

    Private Sub Btn_MsgError_Click(sender As Object, e As EventArgs) Handles Btn_MsgError.Click
        MessageBox.Show("No se pudo guardar el registro.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
    End Sub

End Class
