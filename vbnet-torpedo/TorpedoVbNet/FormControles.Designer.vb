Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormControles
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Grp_Combo = New System.Windows.Forms.GroupBox()
        Me.Lbl_Combo1 = New System.Windows.Forms.Label()
        Me.Cmb_Estados = New System.Windows.Forms.ComboBox()
        Me.Lbl_ComboSeleccion = New System.Windows.Forms.Label()
        Me.Lbl_Combo2 = New System.Windows.Forms.Label()
        Me.Cmb_Manual = New System.Windows.Forms.ComboBox()
        Me.Lbl_ManualSeleccion = New System.Windows.Forms.Label()
        Me.Grp_Texto = New System.Windows.Forms.GroupBox()
        Me.Lbl_SoloNumeros = New System.Windows.Forms.Label()
        Me.Txt_SoloNumeros = New System.Windows.Forms.TextBox()
        Me.Lbl_Rut = New System.Windows.Forms.Label()
        Me.Txt_Rut = New System.Windows.Forms.TextBox()
        Me.Lbl_Email = New System.Windows.Forms.Label()
        Me.Txt_Email = New System.Windows.Forms.TextBox()
        Me.Lbl_Fono = New System.Windows.Forms.Label()
        Me.Msk_Telefono = New System.Windows.Forms.MaskedTextBox()
        Me.Lbl_Resumen = New System.Windows.Forms.Label()
        Me.Grp_Seleccion = New System.Windows.Forms.GroupBox()
        Me.Rb_Persona = New System.Windows.Forms.RadioButton()
        Me.Rb_Empresa = New System.Windows.Forms.RadioButton()
        Me.Rb_Pyme = New System.Windows.Forms.RadioButton()
        Me.Chk_Acepta = New System.Windows.Forms.CheckBox()
        Me.Lbl_Seleccion = New System.Windows.Forms.Label()
        Me.Grp_Grilla = New System.Windows.Forms.GroupBox()
        Me.Dgv_Estados = New System.Windows.Forms.DataGridView()
        Me.Lbl_Grilla = New System.Windows.Forms.Label()
        Me.Grp_Mensajes = New System.Windows.Forms.GroupBox()
        Me.Btn_MsgInfo = New System.Windows.Forms.Button()
        Me.Btn_MsgConfirmar = New System.Windows.Forms.Button()
        Me.Btn_MsgError = New System.Windows.Forms.Button()
        Me.Lbl_MensajeBox = New System.Windows.Forms.Label()
        Me.Erp_Controles = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Grp_Combo.SuspendLayout()
        Me.Grp_Texto.SuspendLayout()
        Me.Grp_Seleccion.SuspendLayout()
        Me.Grp_Grilla.SuspendLayout()
        CType(Me.Dgv_Estados, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grp_Mensajes.SuspendLayout()
        CType(Me.Erp_Controles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Grp_Combo
        '
        Me.Grp_Combo.Controls.Add(Me.Lbl_Combo1)
        Me.Grp_Combo.Controls.Add(Me.Cmb_Estados)
        Me.Grp_Combo.Controls.Add(Me.Lbl_ComboSeleccion)
        Me.Grp_Combo.Controls.Add(Me.Lbl_Combo2)
        Me.Grp_Combo.Controls.Add(Me.Cmb_Manual)
        Me.Grp_Combo.Controls.Add(Me.Lbl_ManualSeleccion)
        Me.Grp_Combo.Location = New System.Drawing.Point(14, 14)
        Me.Grp_Combo.Name = "Grp_Combo"
        Me.Grp_Combo.Size = New System.Drawing.Size(400, 190)
        Me.Grp_Combo.TabIndex = 0
        Me.Grp_Combo.TabStop = False
        Me.Grp_Combo.Text = "ComboBox"
        '
        'Lbl_Combo1
        '
        Me.Lbl_Combo1.AutoSize = True
        Me.Lbl_Combo1.Location = New System.Drawing.Point(14, 24)
        Me.Lbl_Combo1.Name = "Lbl_Combo1"
        Me.Lbl_Combo1.Size = New System.Drawing.Size(236, 13)
        Me.Lbl_Combo1.TabIndex = 0
        Me.Lbl_Combo1.Text = "Enlazado a tabla (ValueMember / DisplayMember)"
        '
        'Cmb_Estados
        '
        Me.Cmb_Estados.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Estados.FormattingEnabled = True
        Me.Cmb_Estados.Location = New System.Drawing.Point(14, 43)
        Me.Cmb_Estados.Name = "Cmb_Estados"
        Me.Cmb_Estados.Size = New System.Drawing.Size(260, 21)
        Me.Cmb_Estados.TabIndex = 1
        '
        'Lbl_ComboSeleccion
        '
        Me.Lbl_ComboSeleccion.AutoSize = True
        Me.Lbl_ComboSeleccion.Location = New System.Drawing.Point(14, 72)
        Me.Lbl_ComboSeleccion.Name = "Lbl_ComboSeleccion"
        Me.Lbl_ComboSeleccion.Size = New System.Drawing.Size(78, 13)
        Me.Lbl_ComboSeleccion.TabIndex = 2
        Me.Lbl_ComboSeleccion.Text = "Sin seleccion"
        '
        'Lbl_Combo2
        '
        Me.Lbl_Combo2.AutoSize = True
        Me.Lbl_Combo2.Location = New System.Drawing.Point(14, 100)
        Me.Lbl_Combo2.Name = "Lbl_Combo2"
        Me.Lbl_Combo2.Size = New System.Drawing.Size(146, 13)
        Me.Lbl_Combo2.TabIndex = 3
        Me.Lbl_Combo2.Text = "Lista manual con objetos"
        '
        'Cmb_Manual
        '
        Me.Cmb_Manual.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Manual.FormattingEnabled = True
        Me.Cmb_Manual.Location = New System.Drawing.Point(14, 119)
        Me.Cmb_Manual.Name = "Cmb_Manual"
        Me.Cmb_Manual.Size = New System.Drawing.Size(260, 21)
        Me.Cmb_Manual.TabIndex = 4
        '
        'Lbl_ManualSeleccion
        '
        Me.Lbl_ManualSeleccion.AutoSize = True
        Me.Lbl_ManualSeleccion.Location = New System.Drawing.Point(14, 148)
        Me.Lbl_ManualSeleccion.Name = "Lbl_ManualSeleccion"
        Me.Lbl_ManualSeleccion.Size = New System.Drawing.Size(78, 13)
        Me.Lbl_ManualSeleccion.TabIndex = 5
        Me.Lbl_ManualSeleccion.Text = "Sin seleccion"
        '
        'Grp_Texto
        '
        Me.Grp_Texto.Controls.Add(Me.Lbl_SoloNumeros)
        Me.Grp_Texto.Controls.Add(Me.Txt_SoloNumeros)
        Me.Grp_Texto.Controls.Add(Me.Lbl_Rut)
        Me.Grp_Texto.Controls.Add(Me.Txt_Rut)
        Me.Grp_Texto.Controls.Add(Me.Lbl_Email)
        Me.Grp_Texto.Controls.Add(Me.Txt_Email)
        Me.Grp_Texto.Controls.Add(Me.Lbl_Fono)
        Me.Grp_Texto.Controls.Add(Me.Msk_Telefono)
        Me.Grp_Texto.Controls.Add(Me.Lbl_Resumen)
        Me.Grp_Texto.Location = New System.Drawing.Point(14, 212)
        Me.Grp_Texto.Name = "Grp_Texto"
        Me.Grp_Texto.Size = New System.Drawing.Size(400, 220)
        Me.Grp_Texto.TabIndex = 1
        Me.Grp_Texto.TabStop = False
        Me.Grp_Texto.Text = "TextBox y validacion"
        '
        'Lbl_SoloNumeros
        '
        Me.Lbl_SoloNumeros.AutoSize = True
        Me.Lbl_SoloNumeros.Location = New System.Drawing.Point(14, 24)
        Me.Lbl_SoloNumeros.Name = "Lbl_SoloNumeros"
        Me.Lbl_SoloNumeros.Size = New System.Drawing.Size(125, 13)
        Me.Lbl_SoloNumeros.TabIndex = 0
        Me.Lbl_SoloNumeros.Text = "Solo numeros (KeyPress)"
        '
        'Txt_SoloNumeros
        '
        Me.Txt_SoloNumeros.Location = New System.Drawing.Point(14, 43)
        Me.Txt_SoloNumeros.Name = "Txt_SoloNumeros"
        Me.Txt_SoloNumeros.Size = New System.Drawing.Size(150, 20)
        Me.Txt_SoloNumeros.TabIndex = 1
        '
        'Lbl_Rut
        '
        Me.Lbl_Rut.AutoSize = True
        Me.Lbl_Rut.Location = New System.Drawing.Point(190, 24)
        Me.Lbl_Rut.Name = "Lbl_Rut"
        Me.Lbl_Rut.Size = New System.Drawing.Size(68, 13)
        Me.Lbl_Rut.TabIndex = 2
        Me.Lbl_Rut.Text = "RUT (Leave)"
        '
        'Txt_Rut
        '
        Me.Txt_Rut.Location = New System.Drawing.Point(190, 43)
        Me.Txt_Rut.Name = "Txt_Rut"
        Me.Txt_Rut.Size = New System.Drawing.Size(160, 20)
        Me.Txt_Rut.TabIndex = 3
        '
        'Lbl_Email
        '
        Me.Lbl_Email.AutoSize = True
        Me.Lbl_Email.Location = New System.Drawing.Point(14, 78)
        Me.Lbl_Email.Name = "Lbl_Email"
        Me.Lbl_Email.Size = New System.Drawing.Size(180, 13)
        Me.Lbl_Email.TabIndex = 4
        Me.Lbl_Email.Text = "Email (Validating + ErrorProvider)"
        '
        'Txt_Email
        '
        Me.Txt_Email.Location = New System.Drawing.Point(14, 97)
        Me.Txt_Email.Name = "Txt_Email"
        Me.Txt_Email.Size = New System.Drawing.Size(300, 20)
        Me.Txt_Email.TabIndex = 5
        '
        'Lbl_Fono
        '
        Me.Lbl_Fono.AutoSize = True
        Me.Lbl_Fono.Location = New System.Drawing.Point(14, 132)
        Me.Lbl_Fono.Name = "Lbl_Fono"
        Me.Lbl_Fono.Size = New System.Drawing.Size(125, 13)
        Me.Lbl_Fono.TabIndex = 6
        Me.Lbl_Fono.Text = "Telefono (MaskedTextBox)"
        '
        'Msk_Telefono
        '
        Me.Msk_Telefono.Location = New System.Drawing.Point(14, 151)
        Me.Msk_Telefono.Mask = "0000-0000"
        Me.Msk_Telefono.Name = "Msk_Telefono"
        Me.Msk_Telefono.Size = New System.Drawing.Size(160, 20)
        Me.Msk_Telefono.TabIndex = 7
        '
        'Lbl_Resumen
        '
        Me.Lbl_Resumen.AutoSize = True
        Me.Lbl_Resumen.Location = New System.Drawing.Point(14, 182)
        Me.Lbl_Resumen.Name = "Lbl_Resumen"
        Me.Lbl_Resumen.Size = New System.Drawing.Size(35, 13)
        Me.Lbl_Resumen.TabIndex = 8
        Me.Lbl_Resumen.Text = "..."
        '
        'Grp_Seleccion
        '
        Me.Grp_Seleccion.Controls.Add(Me.Rb_Persona)
        Me.Grp_Seleccion.Controls.Add(Me.Rb_Empresa)
        Me.Grp_Seleccion.Controls.Add(Me.Rb_Pyme)
        Me.Grp_Seleccion.Controls.Add(Me.Chk_Acepta)
        Me.Grp_Seleccion.Controls.Add(Me.Lbl_Seleccion)
        Me.Grp_Seleccion.Location = New System.Drawing.Point(14, 440)
        Me.Grp_Seleccion.Name = "Grp_Seleccion"
        Me.Grp_Seleccion.Size = New System.Drawing.Size(400, 190)
        Me.Grp_Seleccion.TabIndex = 2
        Me.Grp_Seleccion.TabStop = False
        Me.Grp_Seleccion.Text = "RadioButton / CheckBox"
        '
        'Rb_Persona
        '
        Me.Rb_Persona.AutoSize = True
        Me.Rb_Persona.Location = New System.Drawing.Point(14, 26)
        Me.Rb_Persona.Name = "Rb_Persona"
        Me.Rb_Persona.Size = New System.Drawing.Size(66, 17)
        Me.Rb_Persona.TabIndex = 0
        Me.Rb_Persona.TabStop = True
        Me.Rb_Persona.Text = "Persona"
        Me.Rb_Persona.UseVisualStyleBackColor = True
        '
        'Rb_Empresa
        '
        Me.Rb_Empresa.AutoSize = True
        Me.Rb_Empresa.Location = New System.Drawing.Point(14, 50)
        Me.Rb_Empresa.Name = "Rb_Empresa"
        Me.Rb_Empresa.Size = New System.Drawing.Size(70, 17)
        Me.Rb_Empresa.TabIndex = 1
        Me.Rb_Empresa.TabStop = True
        Me.Rb_Empresa.Text = "Empresa"
        Me.Rb_Empresa.UseVisualStyleBackColor = True
        '
        'Rb_Pyme
        '
        Me.Rb_Pyme.AutoSize = True
        Me.Rb_Pyme.Location = New System.Drawing.Point(14, 74)
        Me.Rb_Pyme.Name = "Rb_Pyme"
        Me.Rb_Pyme.Size = New System.Drawing.Size(52, 17)
        Me.Rb_Pyme.TabIndex = 2
        Me.Rb_Pyme.TabStop = True
        Me.Rb_Pyme.Text = "Pyme"
        Me.Rb_Pyme.UseVisualStyleBackColor = True
        '
        'Chk_Acepta
        '
        Me.Chk_Acepta.AutoSize = True
        Me.Chk_Acepta.Location = New System.Drawing.Point(14, 104)
        Me.Chk_Acepta.Name = "Chk_Acepta"
        Me.Chk_Acepta.Size = New System.Drawing.Size(106, 17)
        Me.Chk_Acepta.TabIndex = 3
        Me.Chk_Acepta.Text = "Acepta terminos"
        Me.Chk_Acepta.UseVisualStyleBackColor = True
        '
        'Lbl_Seleccion
        '
        Me.Lbl_Seleccion.AutoSize = True
        Me.Lbl_Seleccion.Location = New System.Drawing.Point(14, 132)
        Me.Lbl_Seleccion.Name = "Lbl_Seleccion"
        Me.Lbl_Seleccion.Size = New System.Drawing.Size(35, 13)
        Me.Lbl_Seleccion.TabIndex = 4
        Me.Lbl_Seleccion.Text = "..."
        '
        'Grp_Grilla
        '
        Me.Grp_Grilla.Controls.Add(Me.Dgv_Estados)
        Me.Grp_Grilla.Controls.Add(Me.Lbl_Grilla)
        Me.Grp_Grilla.Location = New System.Drawing.Point(428, 14)
        Me.Grp_Grilla.Name = "Grp_Grilla"
        Me.Grp_Grilla.Size = New System.Drawing.Size(418, 420)
        Me.Grp_Grilla.TabIndex = 3
        Me.Grp_Grilla.TabStop = False
        Me.Grp_Grilla.Text = "DataGridView con columna ComboBox"
        '
        'Dgv_Estados
        '
        Me.Dgv_Estados.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Dgv_Estados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Dgv_Estados.Location = New System.Drawing.Point(14, 24)
        Me.Dgv_Estados.Name = "Dgv_Estados"
        Me.Dgv_Estados.Size = New System.Drawing.Size(390, 350)
        Me.Dgv_Estados.TabIndex = 0
        '
        'Lbl_Grilla
        '
        Me.Lbl_Grilla.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Lbl_Grilla.AutoSize = True
        Me.Lbl_Grilla.Location = New System.Drawing.Point(14, 384)
        Me.Lbl_Grilla.Name = "Lbl_Grilla"
        Me.Lbl_Grilla.Size = New System.Drawing.Size(35, 13)
        Me.Lbl_Grilla.TabIndex = 1
        Me.Lbl_Grilla.Text = "..."
        '
        'Grp_Mensajes
        '
        Me.Grp_Mensajes.Controls.Add(Me.Btn_MsgInfo)
        Me.Grp_Mensajes.Controls.Add(Me.Btn_MsgConfirmar)
        Me.Grp_Mensajes.Controls.Add(Me.Btn_MsgError)
        Me.Grp_Mensajes.Controls.Add(Me.Lbl_MensajeBox)
        Me.Grp_Mensajes.Location = New System.Drawing.Point(428, 444)
        Me.Grp_Mensajes.Name = "Grp_Mensajes"
        Me.Grp_Mensajes.Size = New System.Drawing.Size(418, 186)
        Me.Grp_Mensajes.TabIndex = 4
        Me.Grp_Mensajes.TabStop = False
        Me.Grp_Mensajes.Text = "MessageBox"
        '
        'Btn_MsgInfo
        '
        Me.Btn_MsgInfo.Location = New System.Drawing.Point(14, 28)
        Me.Btn_MsgInfo.Name = "Btn_MsgInfo"
        Me.Btn_MsgInfo.Size = New System.Drawing.Size(120, 30)
        Me.Btn_MsgInfo.TabIndex = 0
        Me.Btn_MsgInfo.Text = "Informacion"
        Me.Btn_MsgInfo.UseVisualStyleBackColor = True
        '
        'Btn_MsgConfirmar
        '
        Me.Btn_MsgConfirmar.Location = New System.Drawing.Point(146, 28)
        Me.Btn_MsgConfirmar.Name = "Btn_MsgConfirmar"
        Me.Btn_MsgConfirmar.Size = New System.Drawing.Size(120, 30)
        Me.Btn_MsgConfirmar.TabIndex = 1
        Me.Btn_MsgConfirmar.Text = "Si / No"
        Me.Btn_MsgConfirmar.UseVisualStyleBackColor = True
        '
        'Btn_MsgError
        '
        Me.Btn_MsgError.Location = New System.Drawing.Point(278, 28)
        Me.Btn_MsgError.Name = "Btn_MsgError"
        Me.Btn_MsgError.Size = New System.Drawing.Size(120, 30)
        Me.Btn_MsgError.TabIndex = 2
        Me.Btn_MsgError.Text = "Error"
        Me.Btn_MsgError.UseVisualStyleBackColor = True
        '
        'Lbl_MensajeBox
        '
        Me.Lbl_MensajeBox.AutoSize = True
        Me.Lbl_MensajeBox.Location = New System.Drawing.Point(14, 76)
        Me.Lbl_MensajeBox.Name = "Lbl_MensajeBox"
        Me.Lbl_MensajeBox.Size = New System.Drawing.Size(35, 13)
        Me.Lbl_MensajeBox.TabIndex = 3
        Me.Lbl_MensajeBox.Text = "..."
        '
        'Erp_Controles
        '
        Me.Erp_Controles.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.Erp_Controles.ContainerControl = Me
        '
        'FormControles
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(860, 660)
        Me.Controls.Add(Me.Grp_Combo)
        Me.Controls.Add(Me.Grp_Texto)
        Me.Controls.Add(Me.Grp_Seleccion)
        Me.Controls.Add(Me.Grp_Grilla)
        Me.Controls.Add(Me.Grp_Mensajes)
        Me.MinimumSize = New System.Drawing.Size(876, 698)
        Me.Name = "FormControles"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Ejemplos de controles nativos"
        Me.Grp_Combo.ResumeLayout(False)
        Me.Grp_Combo.PerformLayout()
        Me.Grp_Texto.ResumeLayout(False)
        Me.Grp_Texto.PerformLayout()
        Me.Grp_Seleccion.ResumeLayout(False)
        Me.Grp_Seleccion.PerformLayout()
        Me.Grp_Grilla.ResumeLayout(False)
        Me.Grp_Grilla.PerformLayout()
        CType(Me.Dgv_Estados, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grp_Mensajes.ResumeLayout(False)
        Me.Grp_Mensajes.PerformLayout()
        CType(Me.Erp_Controles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents Grp_Combo As System.Windows.Forms.GroupBox
    Friend WithEvents Lbl_Combo1 As System.Windows.Forms.Label
    Friend WithEvents Cmb_Estados As System.Windows.Forms.ComboBox
    Friend WithEvents Lbl_ComboSeleccion As System.Windows.Forms.Label
    Friend WithEvents Lbl_Combo2 As System.Windows.Forms.Label
    Friend WithEvents Cmb_Manual As System.Windows.Forms.ComboBox
    Friend WithEvents Lbl_ManualSeleccion As System.Windows.Forms.Label
    Friend WithEvents Grp_Texto As System.Windows.Forms.GroupBox
    Friend WithEvents Lbl_SoloNumeros As System.Windows.Forms.Label
    Friend WithEvents Txt_SoloNumeros As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_Rut As System.Windows.Forms.Label
    Friend WithEvents Txt_Rut As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_Email As System.Windows.Forms.Label
    Friend WithEvents Txt_Email As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_Fono As System.Windows.Forms.Label
    Friend WithEvents Msk_Telefono As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Lbl_Resumen As System.Windows.Forms.Label
    Friend WithEvents Grp_Seleccion As System.Windows.Forms.GroupBox
    Friend WithEvents Rb_Persona As System.Windows.Forms.RadioButton
    Friend WithEvents Rb_Empresa As System.Windows.Forms.RadioButton
    Friend WithEvents Rb_Pyme As System.Windows.Forms.RadioButton
    Friend WithEvents Chk_Acepta As System.Windows.Forms.CheckBox
    Friend WithEvents Lbl_Seleccion As System.Windows.Forms.Label
    Friend WithEvents Grp_Grilla As System.Windows.Forms.GroupBox
    Friend WithEvents Dgv_Estados As System.Windows.Forms.DataGridView
    Friend WithEvents Lbl_Grilla As System.Windows.Forms.Label
    Friend WithEvents Grp_Mensajes As System.Windows.Forms.GroupBox
    Friend WithEvents Btn_MsgInfo As System.Windows.Forms.Button
    Friend WithEvents Btn_MsgConfirmar As System.Windows.Forms.Button
    Friend WithEvents Btn_MsgError As System.Windows.Forms.Button
    Friend WithEvents Lbl_MensajeBox As System.Windows.Forms.Label
    Friend WithEvents Erp_Controles As System.Windows.Forms.ErrorProvider
End Class
