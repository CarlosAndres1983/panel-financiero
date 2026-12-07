Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormClientes
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar los componentes del disenador.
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

    'Requerido por el disenador de Windows Forms.
    Private components As System.ComponentModel.IContainer

    'NOTA: el disenador de Windows Forms requiere este metodo.
    'No modificar el contenido a mano salvo que sea necesario.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Pnl_Filtros = New System.Windows.Forms.Panel()
        Me.Lbl_Texto = New System.Windows.Forms.Label()
        Me.Txt_Texto = New System.Windows.Forms.TextBox()
        Me.Lbl_EstadoFiltro = New System.Windows.Forms.Label()
        Me.Cmb_EstadoFiltro = New System.Windows.Forms.ComboBox()
        Me.Lbl_Desde = New System.Windows.Forms.Label()
        Me.Dtp_Desde = New System.Windows.Forms.DateTimePicker()
        Me.Lbl_Hasta = New System.Windows.Forms.Label()
        Me.Dtp_Hasta = New System.Windows.Forms.DateTimePicker()
        Me.Chk_SoloActivos = New System.Windows.Forms.CheckBox()
        Me.Btn_Buscar = New System.Windows.Forms.Button()
        Me.Btn_Limpiar = New System.Windows.Forms.Button()
        Me.Btn_Ejemplos = New System.Windows.Forms.Button()
        Me.Spl_Principal = New System.Windows.Forms.SplitContainer()
        Me.Dgv_Clientes = New System.Windows.Forms.DataGridView()
        Me.Grp_Datos = New System.Windows.Forms.GroupBox()
        Me.Lbl_Rut = New System.Windows.Forms.Label()
        Me.Txt_Rut = New System.Windows.Forms.TextBox()
        Me.Lbl_Nombre = New System.Windows.Forms.Label()
        Me.Txt_Nombre = New System.Windows.Forms.TextBox()
        Me.Lbl_Email = New System.Windows.Forms.Label()
        Me.Txt_Email = New System.Windows.Forms.TextBox()
        Me.Lbl_Telefono = New System.Windows.Forms.Label()
        Me.Txt_Telefono = New System.Windows.Forms.TextBox()
        Me.Lbl_EstadoCliente = New System.Windows.Forms.Label()
        Me.Cmb_EstadoCliente = New System.Windows.Forms.ComboBox()
        Me.Lbl_FechaIngreso = New System.Windows.Forms.Label()
        Me.Dtp_FechaIngreso = New System.Windows.Forms.DateTimePicker()
        Me.Lbl_Monto = New System.Windows.Forms.Label()
        Me.Num_Monto = New System.Windows.Forms.NumericUpDown()
        Me.Chk_Activo = New System.Windows.Forms.CheckBox()
        Me.Btn_Nuevo = New System.Windows.Forms.Button()
        Me.Btn_Guardar = New System.Windows.Forms.Button()
        Me.Btn_Eliminar = New System.Windows.Forms.Button()
        Me.Sts_Principal = New System.Windows.Forms.StatusStrip()
        Me.Lbl_Mensaje = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Lbl_Total = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Erp_Datos = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Pnl_Filtros.SuspendLayout()
        CType(Me.Spl_Principal, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Spl_Principal.Panel1.SuspendLayout()
        Me.Spl_Principal.Panel2.SuspendLayout()
        Me.Spl_Principal.SuspendLayout()
        CType(Me.Dgv_Clientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grp_Datos.SuspendLayout()
        CType(Me.Num_Monto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Sts_Principal.SuspendLayout()
        CType(Me.Erp_Datos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Pnl_Filtros
        '
        Me.Pnl_Filtros.Controls.Add(Me.Lbl_Texto)
        Me.Pnl_Filtros.Controls.Add(Me.Txt_Texto)
        Me.Pnl_Filtros.Controls.Add(Me.Lbl_EstadoFiltro)
        Me.Pnl_Filtros.Controls.Add(Me.Cmb_EstadoFiltro)
        Me.Pnl_Filtros.Controls.Add(Me.Lbl_Desde)
        Me.Pnl_Filtros.Controls.Add(Me.Dtp_Desde)
        Me.Pnl_Filtros.Controls.Add(Me.Lbl_Hasta)
        Me.Pnl_Filtros.Controls.Add(Me.Dtp_Hasta)
        Me.Pnl_Filtros.Controls.Add(Me.Chk_SoloActivos)
        Me.Pnl_Filtros.Controls.Add(Me.Btn_Buscar)
        Me.Pnl_Filtros.Controls.Add(Me.Btn_Limpiar)
        Me.Pnl_Filtros.Controls.Add(Me.Btn_Ejemplos)
        Me.Pnl_Filtros.Dock = System.Windows.Forms.DockStyle.Top
        Me.Pnl_Filtros.Location = New System.Drawing.Point(0, 0)
        Me.Pnl_Filtros.Name = "Pnl_Filtros"
        Me.Pnl_Filtros.Size = New System.Drawing.Size(1120, 88)
        Me.Pnl_Filtros.TabIndex = 0
        '
        'Lbl_Texto
        '
        Me.Lbl_Texto.AutoSize = True
        Me.Lbl_Texto.Location = New System.Drawing.Point(14, 12)
        Me.Lbl_Texto.Name = "Lbl_Texto"
        Me.Lbl_Texto.Size = New System.Drawing.Size(105, 13)
        Me.Lbl_Texto.TabIndex = 0
        Me.Lbl_Texto.Text = "Texto (RUT o nombre)"
        '
        'Txt_Texto
        '
        Me.Txt_Texto.Location = New System.Drawing.Point(14, 31)
        Me.Txt_Texto.MaxLength = 100
        Me.Txt_Texto.Name = "Txt_Texto"
        Me.Txt_Texto.Size = New System.Drawing.Size(190, 20)
        Me.Txt_Texto.TabIndex = 1
        '
        'Lbl_EstadoFiltro
        '
        Me.Lbl_EstadoFiltro.AutoSize = True
        Me.Lbl_EstadoFiltro.Location = New System.Drawing.Point(222, 12)
        Me.Lbl_EstadoFiltro.Name = "Lbl_EstadoFiltro"
        Me.Lbl_EstadoFiltro.Size = New System.Drawing.Size(40, 13)
        Me.Lbl_EstadoFiltro.TabIndex = 2
        Me.Lbl_EstadoFiltro.Text = "Estado"
        '
        'Cmb_EstadoFiltro
        '
        Me.Cmb_EstadoFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_EstadoFiltro.FormattingEnabled = True
        Me.Cmb_EstadoFiltro.Location = New System.Drawing.Point(222, 31)
        Me.Cmb_EstadoFiltro.Name = "Cmb_EstadoFiltro"
        Me.Cmb_EstadoFiltro.Size = New System.Drawing.Size(160, 21)
        Me.Cmb_EstadoFiltro.TabIndex = 3
        '
        'Lbl_Desde
        '
        Me.Lbl_Desde.AutoSize = True
        Me.Lbl_Desde.Location = New System.Drawing.Point(402, 12)
        Me.Lbl_Desde.Name = "Lbl_Desde"
        Me.Lbl_Desde.Size = New System.Drawing.Size(38, 13)
        Me.Lbl_Desde.TabIndex = 4
        Me.Lbl_Desde.Text = "Desde"
        '
        'Dtp_Desde
        '
        Me.Dtp_Desde.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.Dtp_Desde.Location = New System.Drawing.Point(402, 31)
        Me.Dtp_Desde.Name = "Dtp_Desde"
        Me.Dtp_Desde.Size = New System.Drawing.Size(120, 20)
        Me.Dtp_Desde.TabIndex = 5
        '
        'Lbl_Hasta
        '
        Me.Lbl_Hasta.AutoSize = True
        Me.Lbl_Hasta.Location = New System.Drawing.Point(542, 12)
        Me.Lbl_Hasta.Name = "Lbl_Hasta"
        Me.Lbl_Hasta.Size = New System.Drawing.Size(35, 13)
        Me.Lbl_Hasta.TabIndex = 6
        Me.Lbl_Hasta.Text = "Hasta"
        '
        'Dtp_Hasta
        '
        Me.Dtp_Hasta.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.Dtp_Hasta.Location = New System.Drawing.Point(542, 31)
        Me.Dtp_Hasta.Name = "Dtp_Hasta"
        Me.Dtp_Hasta.Size = New System.Drawing.Size(120, 20)
        Me.Dtp_Hasta.TabIndex = 7
        '
        'Chk_SoloActivos
        '
        Me.Chk_SoloActivos.AutoSize = True
        Me.Chk_SoloActivos.Location = New System.Drawing.Point(684, 33)
        Me.Chk_SoloActivos.Name = "Chk_SoloActivos"
        Me.Chk_SoloActivos.Size = New System.Drawing.Size(86, 17)
        Me.Chk_SoloActivos.TabIndex = 8
        Me.Chk_SoloActivos.Text = "Solo activos"
        Me.Chk_SoloActivos.UseVisualStyleBackColor = True
        '
        'Btn_Buscar
        '
        Me.Btn_Buscar.Location = New System.Drawing.Point(806, 29)
        Me.Btn_Buscar.Name = "Btn_Buscar"
        Me.Btn_Buscar.Size = New System.Drawing.Size(100, 27)
        Me.Btn_Buscar.TabIndex = 9
        Me.Btn_Buscar.Text = "Buscar"
        Me.Btn_Buscar.UseVisualStyleBackColor = True
        '
        'Btn_Limpiar
        '
        Me.Btn_Limpiar.Location = New System.Drawing.Point(914, 29)
        Me.Btn_Limpiar.Name = "Btn_Limpiar"
        Me.Btn_Limpiar.Size = New System.Drawing.Size(90, 27)
        Me.Btn_Limpiar.TabIndex = 10
        Me.Btn_Limpiar.Text = "Limpiar"
        Me.Btn_Limpiar.UseVisualStyleBackColor = True
        '
        'Btn_Ejemplos
        '
        Me.Btn_Ejemplos.Location = New System.Drawing.Point(1014, 29)
        Me.Btn_Ejemplos.Name = "Btn_Ejemplos"
        Me.Btn_Ejemplos.Size = New System.Drawing.Size(92, 27)
        Me.Btn_Ejemplos.TabIndex = 11
        Me.Btn_Ejemplos.Text = "Ejemplos"
        Me.Btn_Ejemplos.UseVisualStyleBackColor = True
        '
        'Spl_Principal
        '
        Me.Spl_Principal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Spl_Principal.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.Spl_Principal.Location = New System.Drawing.Point(0, 88)
        Me.Spl_Principal.Name = "Spl_Principal"
        '
        'Spl_Principal.Panel1
        '
        Me.Spl_Principal.Panel1.Controls.Add(Me.Dgv_Clientes)
        Me.Spl_Principal.Panel1MinSize = 600
        '
        'Spl_Principal.Panel2
        '
        Me.Spl_Principal.Panel2.Controls.Add(Me.Grp_Datos)
        Me.Spl_Principal.Panel2MinSize = 340
        Me.Spl_Principal.Size = New System.Drawing.Size(1120, 582)
        Me.Spl_Principal.SplitterDistance = 740
        Me.Spl_Principal.SplitterWidth = 6
        Me.Spl_Principal.TabIndex = 1
        '
        'Dgv_Clientes
        '
        Me.Dgv_Clientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Dgv_Clientes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Dgv_Clientes.Location = New System.Drawing.Point(0, 0)
        Me.Dgv_Clientes.Name = "Dgv_Clientes"
        Me.Dgv_Clientes.Size = New System.Drawing.Size(740, 582)
        Me.Dgv_Clientes.TabIndex = 0
        '
        'Grp_Datos
        '
        Me.Grp_Datos.Controls.Add(Me.Lbl_Rut)
        Me.Grp_Datos.Controls.Add(Me.Txt_Rut)
        Me.Grp_Datos.Controls.Add(Me.Lbl_Nombre)
        Me.Grp_Datos.Controls.Add(Me.Txt_Nombre)
        Me.Grp_Datos.Controls.Add(Me.Lbl_Email)
        Me.Grp_Datos.Controls.Add(Me.Txt_Email)
        Me.Grp_Datos.Controls.Add(Me.Lbl_Telefono)
        Me.Grp_Datos.Controls.Add(Me.Txt_Telefono)
        Me.Grp_Datos.Controls.Add(Me.Lbl_EstadoCliente)
        Me.Grp_Datos.Controls.Add(Me.Cmb_EstadoCliente)
        Me.Grp_Datos.Controls.Add(Me.Lbl_FechaIngreso)
        Me.Grp_Datos.Controls.Add(Me.Dtp_FechaIngreso)
        Me.Grp_Datos.Controls.Add(Me.Lbl_Monto)
        Me.Grp_Datos.Controls.Add(Me.Num_Monto)
        Me.Grp_Datos.Controls.Add(Me.Chk_Activo)
        Me.Grp_Datos.Controls.Add(Me.Btn_Nuevo)
        Me.Grp_Datos.Controls.Add(Me.Btn_Guardar)
        Me.Grp_Datos.Controls.Add(Me.Btn_Eliminar)
        Me.Grp_Datos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grp_Datos.Location = New System.Drawing.Point(0, 0)
        Me.Grp_Datos.Name = "Grp_Datos"
        Me.Grp_Datos.Size = New System.Drawing.Size(374, 582)
        Me.Grp_Datos.TabIndex = 0
        Me.Grp_Datos.TabStop = False
        Me.Grp_Datos.Text = "Datos del cliente"
        '
        'Lbl_Rut
        '
        Me.Lbl_Rut.AutoSize = True
        Me.Lbl_Rut.Location = New System.Drawing.Point(14, 24)
        Me.Lbl_Rut.Name = "Lbl_Rut"
        Me.Lbl_Rut.Size = New System.Drawing.Size(33, 13)
        Me.Lbl_Rut.TabIndex = 0
        Me.Lbl_Rut.Text = "RUT *"
        '
        'Txt_Rut
        '
        Me.Txt_Rut.Location = New System.Drawing.Point(14, 43)
        Me.Txt_Rut.MaxLength = 12
        Me.Txt_Rut.Name = "Txt_Rut"
        Me.Txt_Rut.Size = New System.Drawing.Size(150, 20)
        Me.Txt_Rut.TabIndex = 1
        '
        'Lbl_Nombre
        '
        Me.Lbl_Nombre.AutoSize = True
        Me.Lbl_Nombre.Location = New System.Drawing.Point(14, 75)
        Me.Lbl_Nombre.Name = "Lbl_Nombre"
        Me.Lbl_Nombre.Size = New System.Drawing.Size(54, 13)
        Me.Lbl_Nombre.TabIndex = 2
        Me.Lbl_Nombre.Text = "Nombre *"
        '
        'Txt_Nombre
        '
        Me.Txt_Nombre.Location = New System.Drawing.Point(14, 94)
        Me.Txt_Nombre.MaxLength = 100
        Me.Txt_Nombre.Name = "Txt_Nombre"
        Me.Txt_Nombre.Size = New System.Drawing.Size(310, 20)
        Me.Txt_Nombre.TabIndex = 3
        '
        'Lbl_Email
        '
        Me.Lbl_Email.AutoSize = True
        Me.Lbl_Email.Location = New System.Drawing.Point(14, 126)
        Me.Lbl_Email.Name = "Lbl_Email"
        Me.Lbl_Email.Size = New System.Drawing.Size(32, 13)
        Me.Lbl_Email.TabIndex = 4
        Me.Lbl_Email.Text = "Email"
        '
        'Txt_Email
        '
        Me.Txt_Email.Location = New System.Drawing.Point(14, 145)
        Me.Txt_Email.MaxLength = 100
        Me.Txt_Email.Name = "Txt_Email"
        Me.Txt_Email.Size = New System.Drawing.Size(310, 20)
        Me.Txt_Email.TabIndex = 5
        '
        'Lbl_Telefono
        '
        Me.Lbl_Telefono.AutoSize = True
        Me.Lbl_Telefono.Location = New System.Drawing.Point(14, 177)
        Me.Lbl_Telefono.Name = "Lbl_Telefono"
        Me.Lbl_Telefono.Size = New System.Drawing.Size(49, 13)
        Me.Lbl_Telefono.TabIndex = 6
        Me.Lbl_Telefono.Text = "Telefono"
        '
        'Txt_Telefono
        '
        Me.Txt_Telefono.Location = New System.Drawing.Point(14, 196)
        Me.Txt_Telefono.MaxLength = 30
        Me.Txt_Telefono.Name = "Txt_Telefono"
        Me.Txt_Telefono.Size = New System.Drawing.Size(150, 20)
        Me.Txt_Telefono.TabIndex = 7
        '
        'Lbl_EstadoCliente
        '
        Me.Lbl_EstadoCliente.AutoSize = True
        Me.Lbl_EstadoCliente.Location = New System.Drawing.Point(14, 228)
        Me.Lbl_EstadoCliente.Name = "Lbl_EstadoCliente"
        Me.Lbl_EstadoCliente.Size = New System.Drawing.Size(50, 13)
        Me.Lbl_EstadoCliente.TabIndex = 8
        Me.Lbl_EstadoCliente.Text = "Estado *"
        '
        'Cmb_EstadoCliente
        '
        Me.Cmb_EstadoCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_EstadoCliente.FormattingEnabled = True
        Me.Cmb_EstadoCliente.Location = New System.Drawing.Point(14, 247)
        Me.Cmb_EstadoCliente.Name = "Cmb_EstadoCliente"
        Me.Cmb_EstadoCliente.Size = New System.Drawing.Size(220, 21)
        Me.Cmb_EstadoCliente.TabIndex = 9
        '
        'Lbl_FechaIngreso
        '
        Me.Lbl_FechaIngreso.AutoSize = True
        Me.Lbl_FechaIngreso.Location = New System.Drawing.Point(14, 279)
        Me.Lbl_FechaIngreso.Name = "Lbl_FechaIngreso"
        Me.Lbl_FechaIngreso.Size = New System.Drawing.Size(89, 13)
        Me.Lbl_FechaIngreso.TabIndex = 10
        Me.Lbl_FechaIngreso.Text = "Fecha de ingreso"
        '
        'Dtp_FechaIngreso
        '
        Me.Dtp_FechaIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.Dtp_FechaIngreso.Location = New System.Drawing.Point(14, 298)
        Me.Dtp_FechaIngreso.Name = "Dtp_FechaIngreso"
        Me.Dtp_FechaIngreso.Size = New System.Drawing.Size(150, 20)
        Me.Dtp_FechaIngreso.TabIndex = 11
        '
        'Lbl_Monto
        '
        Me.Lbl_Monto.AutoSize = True
        Me.Lbl_Monto.Location = New System.Drawing.Point(14, 330)
        Me.Lbl_Monto.Name = "Lbl_Monto"
        Me.Lbl_Monto.Size = New System.Drawing.Size(74, 13)
        Me.Lbl_Monto.TabIndex = 12
        Me.Lbl_Monto.Text = "Monto credito"
        '
        'Num_Monto
        '
        Me.Num_Monto.DecimalPlaces = 0
        Me.Num_Monto.Location = New System.Drawing.Point(14, 349)
        Me.Num_Monto.Maximum = New Decimal(New Integer() {999999999, 0, 0, 0})
        Me.Num_Monto.Name = "Num_Monto"
        Me.Num_Monto.Size = New System.Drawing.Size(150, 20)
        Me.Num_Monto.TabIndex = 13
        Me.Num_Monto.ThousandsSeparator = True
        '
        'Chk_Activo
        '
        Me.Chk_Activo.AutoSize = True
        Me.Chk_Activo.Location = New System.Drawing.Point(14, 385)
        Me.Chk_Activo.Name = "Chk_Activo"
        Me.Chk_Activo.Size = New System.Drawing.Size(56, 17)
        Me.Chk_Activo.TabIndex = 14
        Me.Chk_Activo.Text = "Activo"
        Me.Chk_Activo.UseVisualStyleBackColor = True
        '
        'Btn_Nuevo
        '
        Me.Btn_Nuevo.Location = New System.Drawing.Point(14, 425)
        Me.Btn_Nuevo.Name = "Btn_Nuevo"
        Me.Btn_Nuevo.Size = New System.Drawing.Size(96, 30)
        Me.Btn_Nuevo.TabIndex = 15
        Me.Btn_Nuevo.Text = "Nuevo"
        Me.Btn_Nuevo.UseVisualStyleBackColor = True
        '
        'Btn_Guardar
        '
        Me.Btn_Guardar.Location = New System.Drawing.Point(118, 425)
        Me.Btn_Guardar.Name = "Btn_Guardar"
        Me.Btn_Guardar.Size = New System.Drawing.Size(96, 30)
        Me.Btn_Guardar.TabIndex = 16
        Me.Btn_Guardar.Text = "Guardar"
        Me.Btn_Guardar.UseVisualStyleBackColor = True
        '
        'Btn_Eliminar
        '
        Me.Btn_Eliminar.Location = New System.Drawing.Point(222, 425)
        Me.Btn_Eliminar.Name = "Btn_Eliminar"
        Me.Btn_Eliminar.Size = New System.Drawing.Size(102, 30)
        Me.Btn_Eliminar.TabIndex = 17
        Me.Btn_Eliminar.Text = "Eliminar"
        Me.Btn_Eliminar.UseVisualStyleBackColor = True
        '
        'Sts_Principal
        '
        Me.Sts_Principal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.Lbl_Mensaje, Me.Lbl_Total})
        Me.Sts_Principal.Location = New System.Drawing.Point(0, 670)
        Me.Sts_Principal.Name = "Sts_Principal"
        Me.Sts_Principal.Size = New System.Drawing.Size(1120, 30)
        Me.Sts_Principal.TabIndex = 2
        Me.Sts_Principal.Text = "Sts_Principal"
        '
        'Lbl_Mensaje
        '
        Me.Lbl_Mensaje.Name = "Lbl_Mensaje"
        Me.Lbl_Mensaje.Size = New System.Drawing.Size(1057, 25)
        Me.Lbl_Mensaje.Spring = True
        Me.Lbl_Mensaje.Text = "Listo."
        Me.Lbl_Mensaje.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Lbl_Total
        '
        Me.Lbl_Total.Name = "Lbl_Total"
        Me.Lbl_Total.Size = New System.Drawing.Size(48, 25)
        Me.Lbl_Total.Text = ""
        '
        'Erp_Datos
        '
        Me.Erp_Datos.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.Erp_Datos.ContainerControl = Me
        '
        'FormClientes
        '
        Me.AcceptButton = Me.Btn_Buscar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1120, 700)
        Me.Controls.Add(Me.Spl_Principal)
        Me.Controls.Add(Me.Pnl_Filtros)
        Me.Controls.Add(Me.Sts_Principal)
        Me.MinimumSize = New System.Drawing.Size(1000, 620)
        Me.Name = "FormClientes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Torpedo VB.NET - CRUD con DataGridView nativo"
        Me.Pnl_Filtros.ResumeLayout(False)
        Me.Pnl_Filtros.PerformLayout()
        Me.Spl_Principal.Panel1.ResumeLayout(False)
        Me.Spl_Principal.Panel2.ResumeLayout(False)
        CType(Me.Spl_Principal, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Spl_Principal.ResumeLayout(False)
        CType(Me.Dgv_Clientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grp_Datos.ResumeLayout(False)
        Me.Grp_Datos.PerformLayout()
        CType(Me.Num_Monto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Sts_Principal.ResumeLayout(False)
        Me.Sts_Principal.PerformLayout()
        CType(Me.Erp_Datos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents Pnl_Filtros As System.Windows.Forms.Panel
    Friend WithEvents Lbl_Texto As System.Windows.Forms.Label
    Friend WithEvents Txt_Texto As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_EstadoFiltro As System.Windows.Forms.Label
    Friend WithEvents Cmb_EstadoFiltro As System.Windows.Forms.ComboBox
    Friend WithEvents Lbl_Desde As System.Windows.Forms.Label
    Friend WithEvents Dtp_Desde As System.Windows.Forms.DateTimePicker
    Friend WithEvents Lbl_Hasta As System.Windows.Forms.Label
    Friend WithEvents Dtp_Hasta As System.Windows.Forms.DateTimePicker
    Friend WithEvents Chk_SoloActivos As System.Windows.Forms.CheckBox
    Friend WithEvents Btn_Buscar As System.Windows.Forms.Button
    Friend WithEvents Btn_Limpiar As System.Windows.Forms.Button
    Friend WithEvents Btn_Ejemplos As System.Windows.Forms.Button
    Friend WithEvents Spl_Principal As System.Windows.Forms.SplitContainer
    Friend WithEvents Dgv_Clientes As System.Windows.Forms.DataGridView
    Friend WithEvents Grp_Datos As System.Windows.Forms.GroupBox
    Friend WithEvents Lbl_Rut As System.Windows.Forms.Label
    Friend WithEvents Txt_Rut As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_Nombre As System.Windows.Forms.Label
    Friend WithEvents Txt_Nombre As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_Email As System.Windows.Forms.Label
    Friend WithEvents Txt_Email As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_Telefono As System.Windows.Forms.Label
    Friend WithEvents Txt_Telefono As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_EstadoCliente As System.Windows.Forms.Label
    Friend WithEvents Cmb_EstadoCliente As System.Windows.Forms.ComboBox
    Friend WithEvents Lbl_FechaIngreso As System.Windows.Forms.Label
    Friend WithEvents Dtp_FechaIngreso As System.Windows.Forms.DateTimePicker
    Friend WithEvents Lbl_Monto As System.Windows.Forms.Label
    Friend WithEvents Num_Monto As System.Windows.Forms.NumericUpDown
    Friend WithEvents Chk_Activo As System.Windows.Forms.CheckBox
    Friend WithEvents Btn_Nuevo As System.Windows.Forms.Button
    Friend WithEvents Btn_Guardar As System.Windows.Forms.Button
    Friend WithEvents Btn_Eliminar As System.Windows.Forms.Button
    Friend WithEvents Sts_Principal As System.Windows.Forms.StatusStrip
    Friend WithEvents Lbl_Mensaje As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents Lbl_Total As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents Erp_Datos As System.Windows.Forms.ErrorProvider
End Class
