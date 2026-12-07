# Torpedo VB.NET / WinForms

Chuleta para una prueba técnica de **VB.NET + WinForms + SQL Server**. Todo lo que sigue está probado en la solución `TorpedoVbNet` de esta carpeta.

> **Contexto de la prueba:** desarrollo .NET (C#/VB.NET), SQL Server, APIs REST, Blazor, IIS, Git/SVN. Puedes usar internet, no IA. La estrategia es simple: grilla + CRUD + capas + SQL parametrizado, bien explicado.

## Índice

0. [Los primeros 10 minutos](#0-los-primeros-10-minutos)
1. [Lo que conviene decir en voz alta](#1-lo-que-conviene-decir-en-voz-alta)
2. [ComponentOne no es nativo](#2-componentone-no-es-nativo)
3. [Crear el proyecto desde cero](#3-crear-el-proyecto-desde-cero)
4. [DataGridView: el 80% de la prueba](#4-datagridview-el-80-de-la-prueba)
5. [ComboBox](#5-combobox)
6. [TextBox, MaskedTextBox y NumericUpDown](#6-textbox-maskedtextbox-y-numericupdown)
7. [RadioButton, CheckBox y GroupBox](#7-radiobutton-checkbox-y-groupbox)
8. [DateTimePicker](#8-datetimepicker)
9. [ADO.NET: conexión, parámetros y SP](#9-adonet-conexión-parámetros-y-sp)
10. [SQL Server para la prueba](#10-sql-server-para-la-prueba)
11. [Consumir una API REST desde WinForms](#11-consumir-una-api-rest-desde-winforms)
12. [Recetas express](#12-recetas-express)
13. [Errores frecuentes](#13-errores-frecuentes)
14. [Si la prueba termina siendo web o Blazor](#14-si-la-prueba-termina-siendo-web-o-blazor)

---

## 0. Los primeros 10 minutos

Si te dan un notebook y una base vacía, este es el orden que evita perder tiempo:

1. **Pregunta la versión**: ¿.NET Framework 4.8 o .NET 8/9? ¿SQL Server local o remoto? ¿Hay Visual Studio con diseñador WinForms?
2. **Crea la solución** (sección 3) y verifica que el formulario abre.
3. **Crea la tabla y el SP** (sección 10) antes de escribir la UI.
4. **Arma la grilla** (sección 4) y muestra datos.
5. **Agrega filtros**, luego **Guardar**, luego **Eliminar**.
6. **Valida** (sección 6) y muestra mensajes en un `StatusStrip` o `MessageBox`.
7. Si sobra tiempo: combo, checkbox, exportar, paginación, transacción.

Regla de oro: **primero que compile y muestre datos; después que se vea bonito**.

---

## 1. Lo que conviene decir en voz alta

No basta con que funcione. En una prueba técnica evalúan cómo piensas. Frases que suman:

- "Separo el formulario de la lógica de datos: el formulario no arma SQL, llama a una clase."
- "Uso parámetros, no concatenación, para evitar inyección SQL y problemas de formato."
- "La conexión se abre lo más tarde posible y se cierra con `Using`."
- "El SP devuelve un `DataSet`/`DataTable`; si solo necesito un valor uso `ExecuteScalar`."
- "Valido en el formulario **y** en el servidor: el formulario es comodidad, el servidor es la regla."
- "Para insertar y actualizar uso el mismo SP con `@pId = 0`."
- "Si hay dos tablas, uso transacción: o se graban las dos o ninguna."
- "Después de guardar vuelvo a consultar para no duplicar la lógica de filtros."
- "El ID no se muestra en la grilla, pero se guarda en una columna oculta."

---

## 2. ComponentOne no es nativo

Aclaración importante: **`C1TrueDBGrid` y `C1FlexGrid` son ComponentOne**, no controles de Visual Studio. El control nativo de WinForms es **`DataGridView`**.

Si en la prueba no está instalado ComponentOne:

- El diseñador mostrará errores al abrir formularios con `C1...`.
- No intentes referenciar esas DLL: usa `DataGridView`.
- La lógica (capas, SQL, validaciones) se conserva; cambia la forma de configurar la grilla.

### Tabla de equivalencias

| ComponentOne (`C1TrueDBGrid` / `C1FlexGrid`) | Nativo (`DataGridView`) |
| --- | --- |
| `C1TrueDBGrid`, `C1FlexGrid` | `DataGridView` |
| `.Columns(i).Caption` | `.Columns(i).HeaderText` |
| `.Columns(i).DataField` | `.Columns(i).DataPropertyName` |
| `.Splits(0).DisplayColumns(i).Width` | `.Columns(i).Width` |
| `.Splits(0).DisplayColumns(i).Visible` | `.Columns(i).Visible` |
| `.Splits(0).DisplayColumns(i).Locked` | `.Columns(i).ReadOnly` |
| `.Splits(0).DisplayColumns(i).Style.HorizontalAlignment` | `.Columns(i).DefaultCellStyle.Alignment` |
| `.Columns(i).NumberFormat` | `.Columns(i).DefaultCellStyle.Format` |
| `.Splits(0).DisplayColumns(i).HeadingStyle.HorizontalAlignment` | `.ColumnHeadersDefaultCellStyle.Alignment` |
| `.Splits(0).DisplayColumns(i).FetchStyle` | No existe (carga virtual); se usa `VirtualMode` si hace falta |
| `.AllowFilter` | No existe; se usa un `TextBox` + `DataView.RowFilter` o filtro SQL |
| `.ColumnFooters` | No existe; se usa un `Label`/`StatusStrip` o una segunda grilla |
| `.MultiSelect` | `.MultiSelect` |
| `.Row` | `.CurrentRow.Index` |
| `.RowCount` | `.Rows.Count` |
| `.DataSource = DataTable` | `.DataSource = DataTable` (igual) |
| `AlignHorzEnum.Center` | `DataGridViewContentAlignment.MiddleCenter` |
| Columnas con checkbox | `DataGridViewCheckBoxColumn` |

### Traducción de `FormateaGrillaPropuesta2`

Tu código de ComponentOne hacía esto por cada columna:

```vb
LInt_Col = LInt_Col + 1
.Columns(LInt_Col).Caption = "Cliente"
.Columns(LInt_Col).DataField = "NOMBRES_CLIENTE"
.Splits(0).DisplayColumns(LInt_Col).Width = 150
.Splits(0).DisplayColumns(LInt_Col).Visible = True
.Splits(0).DisplayColumns(LInt_Col).Locked = False
.Splits(0).DisplayColumns(LInt_Col).Style.HorizontalAlignment = AlignHorzEnum.Near
.Columns(LInt_Col).NumberFormat = "###,###,##0.00"
```

En nativo se convierte en:

```vb
Dim col As New DataGridViewTextBoxColumn()
col.Name = "NOMBRES_CLIENTE"
col.DataPropertyName = "NOMBRES_CLIENTE"
col.HeaderText = "Cliente"
col.Width = 150
col.Visible = True
col.ReadOnly = True
col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
col.DefaultCellStyle.Format = "N0"
Dgv_Clientes.Columns.Add(col)
```

Y para no repetir 10 líneas por columna, un helper como el de la solución:

```vb
Private Sub AgregarColumnaTexto(nombre As String, titulo As String, ancho As Integer,
                                alineacion As DataGridViewContentAlignment,
                                visible As Boolean, soloLectura As Boolean,
                                Optional formato As String = "")
    Dim col As New DataGridViewTextBoxColumn()
    col.Name = nombre
    col.DataPropertyName = nombre
    col.HeaderText = titulo
    col.Width = ancho
    col.Visible = visible
    col.ReadOnly = soloLectura
    col.DefaultCellStyle.Alignment = alineacion
    If formato.Length > 0 Then col.DefaultCellStyle.Format = formato
    Dgv_Clientes.Columns.Add(col)
End Sub
```

> Ojo: `AutoGenerateColumns = False` **antes** de asignar `DataSource`. Si no, el grid crea las columnas por su cuenta y luego aparecen duplicadas.

---

## 3. Crear el proyecto desde cero

1. **Visual Studio → Crear proyecto → Visual Basic → Aplicación de Windows Forms (.NET Framework)**.
2. Framework: **.NET Framework 4.8** (la opción más compatible con empresas que aún tienen sistemas legacy).
3. Nombre: `PruebaTecnica` o similar.
4. Agrega la cadena de conexión en `App.config`:

```xml
<configuration>
  <connectionStrings>
    <add name="MiBase"
         connectionString="Server=.\SQLEXPRESS;Database=MiBase;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False"
         providerName="System.Data.SqlClient" />
  </connectionStrings>
</configuration>
```

5. Referencias necesarias para ADO.NET clásico: `System`, `System.Data`, `System.Configuration`, `System.Windows.Forms`, `System.Drawing`.
6. Si usas `HttpClient`: agrega `System.Net.Http`. Si usas `JavaScriptSerializer`: agrega `System.Web.Extensions`.
7. Si el equipo tiene **.NET 8/9**, el proyecto se crea igual pero cambia el proveedor: `Microsoft.Data.SqlClient` (NuGet) en vez de `System.Data.SqlClient`.

---

## 4. DataGridView: el 80% de la prueba

### 4.1 Propiedades base

```vb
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
End With
```

Si la grilla es solo para ver, agrega `.ReadOnly = True`. Si el usuario edita celdas, déjala editable y valida en `CellValidating` o antes de guardar.

### 4.2 Llenar desde `DataSet` / `DataTable`

```vb
Dim ds As DataSet = objClientes.Cliente_Consultar(...)
Dgv_Clientes.DataSource = ds.Tables("CLIENTES")
```

o directamente un `DataTable`:

```vb
Dgv_Clientes.DataSource = objClientes.Cliente_Consultar_SinSp(txtTexto.Text, mensaje)
```

### 4.3 Columnas a mano (recomendado en pruebas)

```vb
Dgv_Clientes.Columns.Clear()

Dim colRut As New DataGridViewTextBoxColumn()
colRut.Name = "Rut"                       ' nombre interno
colRut.DataPropertyName = "Rut"           ' columna del DataTable
colRut.HeaderText = "RUT"                 ' lo que ve el usuario
colRut.Width = 95
colRut.ReadOnly = True
Dgv_Clientes.Columns.Add(colRut)
```

Para una columna oculta (el ID):

```vb
Dim colId As New DataGridViewTextBoxColumn()
colId.Name = "IdCliente"
colId.DataPropertyName = "IdCliente"
colId.Visible = False
Dgv_Clientes.Columns.Add(colId)
```

### 4.4 Columna checkbox (equivalente a `CHK_ENVIAR`)

El patrón de tu trabajo anterior se traduce tal cual: agregas una columna a la tabla y luego la enlazas.

```vb
' 1) Agregar la columna a la tabla
Dim col As DataColumn = dt.Columns.Add("SEL", GetType(Boolean))
col.DefaultValue = False
col.SetOrdinal(0)

For Each fila As DataRow In dt.Rows
    fila("SEL") = False
Next

' 2) Enlazarla en la grilla
Dim colSel As New DataGridViewCheckBoxColumn()
colSel.Name = "SEL"
colSel.DataPropertyName = "SEL"
colSel.HeaderText = ""
colSel.Width = 30
Dgv_Clientes.Columns.Add(colSel)

Dgv_Clientes.DataSource = dt
```

Para que el check se guarde apenas se hace clic (y no al salir de la fila):

```vb
Private Sub Dgv_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) _
        Handles Dgv_Clientes.CurrentCellDirtyStateChanged

    If Dgv_Clientes.IsCurrentCellDirty AndAlso
       TypeOf Dgv_Clientes.CurrentCell Is DataGridViewCheckBoxCell Then
        Dgv_Clientes.CommitEdit(DataGridViewDataErrorContexts.Commit)
    End If
End Sub
```

Y para contar marcados:

```vb
Dim marcados As Integer = 0
For Each fila As DataGridViewRow In Dgv_Clientes.Rows
    If Convert.ToBoolean(fila.Cells("SEL").Value) Then marcados += 1
Next
Lbl_Total.Text = "Marcados: " & marcados
```

### 4.5 Columna combo dentro de la grilla

```vb
Dim colEstado As New DataGridViewComboBoxColumn()
colEstado.Name = "IdEstado"
colEstado.DataPropertyName = "IdEstado"
colEstado.HeaderText = "Estado"
colEstado.Width = 160
colEstado.DataSource = dtEstados        ' DataTable con IdEstado y Descripcion
colEstado.DisplayMember = "Descripcion"
colEstado.ValueMember = "IdEstado"
colEstado.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
Dgv_Clientes.Columns.Add(colEstado)
```

Tres reglas para que no explote:

1. El `DataSource` del combo debe ser **otra tabla** (el catálogo), no la misma tabla de la grilla.
2. Los valores de la columna deben existir en el catálogo.
3. Maneja `DataError` para que un valor inválido no cierre la aplicación:

```vb
Private Sub Dgv_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) _
        Handles Dgv_Clientes.DataError
    e.ThrowException = False
    Lbl_Mensaje.Text = "Valor no válido: " & e.Exception.Message
End Sub
```

### 4.6 Leer la fila actual

```vb
If Dgv_Clientes.CurrentRow Is Nothing Then Exit Sub

Dim id As Integer = Convert.ToInt32(Dgv_Clientes.CurrentRow.Cells("IdCliente").Value)
Dim nombre As String = Convert.ToString(Dgv_Clientes.CurrentRow.Cells("Nombre").Value)
Dim activo As Boolean = Convert.ToBoolean(Dgv_Clientes.CurrentRow.Cells("Activo").Value)
```

Con `DBNull`:

```vb
Dim email As String = ""
If Not Convert.IsDBNull(fila.Cells("Email").Value) Then
    email = Convert.ToString(fila.Cells("Email").Value)
End If
```

### 4.7 Seleccionar una fila por ID

```vb
For Each fila As DataGridViewRow In Dgv_Clientes.Rows
    If Convert.ToInt32(fila.Cells("IdCliente").Value) = id Then
        fila.Selected = True
        Dgv_Clientes.CurrentCell = fila.Cells("Rut")
        Exit For
    End If
Next
```

### 4.8 Editar en la grilla y guardar

La forma corta y segura para una prueba es recorrer las filas y llamar al SP por cada una, dentro de una transacción si son varias:

```vb
For Each fila As DataGridViewRow In Dgv_Clientes.Rows
    If fila.IsNewRow Then Continue For

    Dim id As Integer = Convert.ToInt32(fila.Cells("IdCliente").Value)
    Dim nombre As String = Convert.ToString(fila.Cells("Nombre").Value).Trim()

    If nombre.Length = 0 Then
        MessageBox.Show("La fila " & (fila.Index + 1) & " no tiene nombre.")
        Exit Sub
    End If

    objClientes.Cliente_Guardar(id, ...)
Next

Buscar()   ' volver a consultar para refrescar
```

> Si la grilla está enlazada a un `DataTable`, los cambios quedan en memoria. No se guardan solos: hay que ejecutar el SP o `SqlDataAdapter.Update`.

### 4.9 Formato condicional

```vb
Private Sub Dgv_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) _
        Handles Dgv_Clientes.CellFormatting

    If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

    If Dgv_Clientes.Columns(e.ColumnIndex).Name = "MontoCredito" Then
        Dim monto As Decimal = 0D
        If e.Value IsNot Nothing AndAlso Not Convert.IsDBNull(e.Value) Then
            monto = Convert.ToDecimal(e.Value)
        End If
        e.CellStyle.ForeColor = If(monto >= 2000000D, Color.DarkGreen, Color.Black)
    End If
End Sub
```

### 4.10 Totales (no hay footers nativos)

```vb
Dim total As Decimal = 0D
For Each fila As DataRow In dt.Rows
    total += Convert.ToDecimal(fila("MontoCredito"))
Next
Lbl_Total.Text = "Total: " & total.ToString("N0")
```

Si necesitas un footer visible, las opciones son:

- Un `Label` debajo de la grilla.
- Un `StatusStrip` (lo que usa la solución).
- Una segunda grilla de una sola fila.
- `DataGridView` con `Dock = Fill` y un panel abajo.

### 4.11 Filtro sobre datos ya cargados (`AllowFilter` de C1)

```vb
Dim vista As New DataView(dt)
vista.RowFilter = "Nombre LIKE '%" & texto.Replace("'", "''") & "%'"
Dgv_Clientes.DataSource = vista
```

Es filtro en memoria (rápido para pocos datos). Si la tabla es grande, filtra en SQL.

### 4.12 Navegación con `BindingSource`

```vb
Private ReadOnly _bs As New BindingSource()

' cargar
_bs.DataSource = dt
Dgv_Clientes.DataSource = _bs

' navegar
_bs.MoveNext()
_bs.MovePrevious()
_bs.Position = 0

' filtro
_bs.Filter = "Activo = True"
```

### 4.13 Exportar a CSV

```vb
Imports System.IO
Imports System.Text

Private Sub ExportarCsv(ruta As String)
    Dim sb As New StringBuilder()

    ' Encabezados
    Dim titulos As New List(Of String)()
    For Each col As DataGridViewColumn In Dgv_Clientes.Columns
        If col.Visible Then titulos.Add(col.HeaderText)
    Next
    sb.AppendLine(String.Join(";", titulos))

    ' Filas
    For Each fila As DataGridViewRow In Dgv_Clientes.Rows
        If fila.IsNewRow Then Continue For

        Dim valores As New List(Of String)()
        For Each col As DataGridViewColumn In Dgv_Clientes.Columns
            If Not col.Visible Then Continue For
            Dim valor As String = Convert.ToString(fila.Cells(col.Index).Value)
            valores.Add(valor.Replace(";", ",").Replace(vbCrLf, " "))
        Next
        sb.AppendLine(String.Join(";", valores))
    Next

    File.WriteAllText(ruta, sb.ToString(), Encoding.UTF8)
End Sub
```

Evita `Microsoft.Office.Interop.Excel`: requiere Excel instalado, es lento y falla en servidores.

---

## 5. ComboBox

### 5.1 Enlazado a una tabla (el más común)

```vb
Dim dt As DataTable = objCatalogos.Estado_Listar(mensaje)

Cmb_Estado.DataSource = dt
Cmb_Estado.DisplayMember = "Descripcion"   ' lo que ve el usuario
Cmb_Estado.ValueMember = "IdEstado"        ' lo que se guarda
Cmb_Estado.SelectedIndex = -1              ' sin selección
Cmb_Estado.DropDownStyle = ComboBoxStyle.DropDownList  ' no permite escribir
```

Leer el valor:

```vb
If Cmb_Estado.SelectedIndex >= 0 Then
    Dim idEstado As Integer = Convert.ToInt32(Cmb_Estado.SelectedValue)
End If
```

> El orden importa: primero `DataSource`, después `DisplayMember`/`ValueMember`, y al final `SelectedValue` o `SelectedIndex`. Si asignas `SelectedValue` antes del `DataSource`, no pasa nada.

### 5.2 Opción "(Todos)" en un filtro

```vb
Dim filaTodos As DataRow = dt.NewRow()
filaTodos("IdEstado") = 0
filaTodos("Descripcion") = "(Todos)"
dt.Rows.InsertAt(filaTodos, 0)

Cmb_EstadoFiltro.DataSource = dt
Cmb_EstadoFiltro.DisplayMember = "Descripcion"
Cmb_EstadoFiltro.ValueMember = "IdEstado"
Cmb_EstadoFiltro.SelectedIndex = 0
```

Y al buscar:

```vb
Dim idEstado As Integer? = Nothing
If Cmb_EstadoFiltro.SelectedIndex > 0 Then
    idEstado = Convert.ToInt32(Cmb_EstadoFiltro.SelectedValue)
End If
```

### 5.3 Combo manual con objetos

```vb
Private Class TipoDocumento
    Public Property Codigo As String
    Public Property Nombre As String

    Public Overrides Function ToString() As String
        Return Nombre
    End Function
End Class

Cmb_Manual.Items.Clear()
Cmb_Manual.Items.Add(New TipoDocumento With {.Codigo = "FAC", .Nombre = "Factura"})
Cmb_Manual.Items.Add(New TipoDocumento With {.Codigo = "BOL", .Nombre = "Boleta"})
Cmb_Manual.SelectedIndex = -1
```

Leer:

```vb
Dim doc As TipoDocumento = TryCast(Cmb_Manual.SelectedItem, TipoDocumento)
If doc IsNot Nothing Then
    MessageBox.Show(doc.Codigo)
End If
```

### 5.4 Errores típicos

| Síntoma | Causa | Solución |
| --- | --- | --- |
| El combo muestra "System.Data.DataRowView" | Falta `DisplayMember` | Asígnalo después del `DataSource` |
| `SelectedValue` llega `Nothing` | Se asignó antes del `DataSource` o no hay selección | Verifica `SelectedIndex` |
| `Conversion from type 'DBNull' to type 'Integer'` | La fila tiene NULL | Usa `Convert.IsDBNull` o `If(...)` |
| Dos combos se mueven juntos | Comparten el mismo `DataTable` | Usa `dt.Copy()` para cada combo |
| Al cambiar el combo se dispara el evento al cargar | `SelectedIndexChanged` durante el binding | Usa una bandera `_cargando` |

---

## 6. TextBox, MaskedTextBox y NumericUpDown

### 6.1 Obligatorio + `Trim`

```vb
If String.IsNullOrWhiteSpace(Txt_Nombre.Text) Then
    Erp_Datos.SetError(Txt_Nombre, "El nombre es obligatorio.")
    Txt_Nombre.Focus()
    Exit Sub
End If
Erp_Datos.SetError(Txt_Nombre, "")

Dim nombre As String = Txt_Nombre.Text.Trim()
```

### 6.2 Solo números (KeyPress)

```vb
Private Sub Txt_Numero_KeyPress(sender As Object, e As KeyPressEventArgs) _
        Handles Txt_Numero.KeyPress

    If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
        e.Handled = True
    End If
End Sub
```

Para decimales, permite coma o punto y solo un separador:

```vb
If Not Char.IsControl(e.KeyChar) AndAlso
   Not Char.IsDigit(e.KeyChar) AndAlso
   e.KeyChar <> ","c AndAlso e.KeyChar <> "."c Then
    e.Handled = True
End If

If (e.KeyChar = ","c OrElse e.KeyChar = "."c) AndAlso
   (Txt_Monto.Text.Contains(",") OrElse Txt_Monto.Text.Contains(".")) Then
    e.Handled = True
End If
```

### 6.3 Validar un correo simple

```vb
Dim correo As String = Txt_Email.Text.Trim()
If correo.Length > 0 AndAlso Not (correo.Contains("@") AndAlso correo.Contains(".")) Then
    Erp_Datos.SetError(Txt_Email, "El correo no parece válido.")
    Exit Sub
End If
Erp_Datos.SetError(Txt_Email, "")
```

### 6.4 Validar RUT chileno (módulo 11)

```vb
Public Function RutValido(rut As String) As Boolean
    Dim limpio As String = rut.Replace(".", "").Replace("-", "").Trim().ToUpperInvariant()
    If limpio.Length < 2 Then Return False

    Dim cuerpo As String = limpio.Substring(0, limpio.Length - 1)
    Dim dv As Char = limpio.Chars(limpio.Length - 1)

    Dim numero As Integer
    If Not Integer.TryParse(cuerpo, numero) Then Return False

    Dim suma As Integer = 0
    Dim multiplo As Integer = 2

    For i As Integer = cuerpo.Length - 1 To 0 Step -1
        suma += Integer.Parse(cuerpo.Chars(i).ToString()) * multiplo
        multiplo += 1
        If multiplo > 7 Then multiplo = 2
    Next

    Dim resto As Integer = 11 - (suma Mod 11)
    Dim esperado As String

    Select Case resto
        Case 11
            esperado = "0"
        Case 10
            esperado = "K"
        Case Else
            esperado = resto.ToString()
    End Select

    Return dv.ToString() = esperado
End Function
```

### 6.5 `ErrorProvider`

```vb
' En el diseñador: un ErrorProvider llamado Erp_Datos,
' con ContainerControl = el formulario.

Erp_Datos.SetError(Txt_Rut, "El RUT es obligatorio.")
Erp_Datos.SetError(Txt_Rut, "")   ' limpiar
```

### 6.6 `MaskedTextBox`

```vb
Msk_Telefono.Mask = "0000-0000"
Msk_Telefono.Text = "12345678"
' .Text devuelve "1234-5678"
```

Si el usuario puede dejar el campo vacío, revisa `.MaskFull` o `.Text.Trim()` antes de convertir.

### 6.7 Dinero: `NumericUpDown` mejor que `TextBox`

```vb
Num_Monto.DecimalPlaces = 0
Num_Monto.Maximum = 999999999D
Num_Monto.ThousandsSeparator = True
Dim monto As Decimal = Num_Monto.Value
```

Convierte siempre a `Decimal`, no a `Double`, para montos.

### 6.8 Enter para buscar

```vb
Private Sub Txt_Texto_KeyDown(sender As Object, e As KeyEventArgs) Handles Txt_Texto.KeyDown
    If e.KeyCode = Keys.Enter Then
        e.SuppressKeyPress = True
        Buscar()
    End If
End Sub
```

O asigna `Me.AcceptButton = Btn_Buscar` en el formulario.

---

## 7. RadioButton, CheckBox y GroupBox

Los `RadioButton` que están dentro del **mismo contenedor** (`GroupBox`, `Panel`) se comportan como grupo: solo uno queda seleccionado. No necesitas código para eso.

```vb
Private Sub TipoCliente_CheckedChanged(sender As Object, e As EventArgs) _
        Handles Rb_Persona.CheckedChanged, Rb_Empresa.CheckedChanged, Rb_Pyme.CheckedChanged

    If Rb_Persona.Checked Then
        Lbl_Seleccion.Text = "Persona"
    ElseIf Rb_Empresa.Checked Then
        Lbl_Seleccion.Text = "Empresa"
    ElseIf Rb_Pyme.Checked Then
        Lbl_Seleccion.Text = "Pyme"
    End If
End Sub

Dim esEmpresa As Boolean = Rb_Empresa.Checked
```

CheckBox:

```vb
Dim activo As Boolean = Chk_Activo.Checked

' opcional: tres estados
Chk_Activo.ThreeState = True
' CheckState.Checked / Unchecked / Indeterminate
```

Reglas prácticas:

- Usa `GroupBox` para separar grupos de radio buttons.
- No uses el `Text` del radio como dato: usa una bandera o un código fijo.
- Para "acepto términos", valida `Checked` antes de guardar y muestra `MessageBox`.

---

## 8. DateTimePicker

```vb
' Rango
Dtp_Desde.MinDate = New Date(2020, 1, 1)
Dtp_Desde.MaxDate = DateTime.Today

' Valor (sin hora)
Dim desde As Date = Dtp_Desde.Value.Date
Dim hasta As Date = Dtp_Hasta.Value.Date

' Comparar
If desde > hasta Then
    MessageBox.Show("La fecha desde no puede ser mayor que la hasta.")
    Exit Sub
End If

' Formato visible
Dtp_Desde.Format = DateTimePickerFormat.Short
```

En SQL usa `SqlDbType.Date` y `.Value.Date`; así no se cuela la hora y el filtro `BETWEEN` no pierde registros del último día.

---

## 9. ADO.NET: conexión, parámetros y SP

### 9.1 Cadena de conexión desde `App.config`

```vb
Imports System.Configuration

Dim cs As ConnectionStringSettings = ConfigurationManager.ConnectionStrings("MiBase")
Dim cadena As String = cs.ConnectionString
```

Nunca escribas usuario/clave en el código. En producción se usan secretos o autenticación integrada.

### 9.2 Abrir y cerrar con `Using`

```vb
Using cn As New SqlConnection(cadena)
    cn.Open()
    ' ...
End Using
```

`Using` llama a `Dispose` aunque haya excepción. La conexión vuelve al **pool**; no se destruye físicamente.

### 9.3 Llamar un SP con parámetros

```vb
Imports System.Data
Imports System.Data.SqlClient

Using cn As New SqlConnection(cadena)
    cn.Open()

    Using cmd As New SqlCommand("dbo.Rcp_Cliente_Consultar", cn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandTimeout = 30

        cmd.Parameters.Add("@pIdCliente", SqlDbType.Int).Value = DBNull.Value
        cmd.Parameters.Add("@pTexto", SqlDbType.VarChar, 100).Value = "ana"
        cmd.Parameters.Add("@pIdEstado", SqlDbType.Int).Value = DBNull.Value
        cmd.Parameters.Add("@pFechaDesde", SqlDbType.Date).Value = New Date(2026, 1, 1)
        cmd.Parameters.Add("@pFechaHasta", SqlDbType.Date).Value = DateTime.Today

        Using da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            da.Fill(ds, "CLIENTES")
            Dgv_Clientes.DataSource = ds.Tables("CLIENTES")
        End Using
    End Using
End Using
```

`AddWithValue` funciona, pero declara **tipo y tamaño** explícitos. Un `VarChar` enviado como `NVarChar` puede impedir que SQL use un índice.

### 9.4 Insertar y obtener el ID

```vb
Using cmd As New SqlCommand("dbo.Rcp_Cliente_Guardar", cn)
    cmd.CommandType = CommandType.StoredProcedure
    cmd.Parameters.Add("@pIdCliente", SqlDbType.Int).Value = 0
    ' ... resto de parámetros ...
    Dim id As Integer = Convert.ToInt32(cmd.ExecuteScalar())
End Using
```

El SP termina con `SELECT @pIdCliente AS IdCliente;`. `ExecuteScalar` devuelve la primera columna de la primera fila.

### 9.5 `ExecuteNonQuery` y `SET NOCOUNT ON`

Si el SP tiene `SET NOCOUNT ON`, `ExecuteNonQuery` devuelve **-1**, no las filas afectadas. Para saber cuántas filas se borraron usa un parámetro `OUTPUT`:

```sql
CREATE OR ALTER PROCEDURE dbo.Rcp_Cliente_Eliminar
    @pIdCliente      INT,
    @pFilasAfectadas INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Cliente WHERE IdCliente = @pIdCliente;
    SET @pFilasAfectadas = @@ROWCOUNT;
END;
```

```vb
Dim filas As New SqlParameter("@pFilasAfectadas", SqlDbType.Int)
filas.Direction = ParameterDirection.Output
cmd.Parameters.Add(filas)
cmd.ExecuteNonQuery()

If Convert.ToInt32(filas.Value) = 0 Then
    MessageBox.Show("El registro ya no existe.")
End If
```

### 9.6 `DataReader` vs `DataAdapter`

| | `SqlDataReader` | `SqlDataAdapter` / `DataSet` |
| --- | --- | --- |
| Velocidad | Muy rápido | Más lento (materializa todo) |
| Memoria | Baja (streaming) | Alta |
| Uso | Recorrer una vez | Enlazar a grilla, desconectado |
| Conexión | Abierta mientras lees | Se cierra al terminar `Fill` |
| Código | `While reader.Read()` | `da.Fill(dt)` |

`DataReader`:

```vb
Using cmd As New SqlCommand("SELECT IdCliente, Nombre FROM dbo.Cliente", cn)
    Using reader As SqlDataReader = cmd.ExecuteReader()
        While reader.Read()
            Dim id As Integer = reader.GetInt32(0)
            Dim nombre As String = reader.GetString(1)
            ' ...
        End While
    End Using
End Using
```

`DataAdapter` es el que usas para llenar una grilla.

### 9.7 DataSet, DataTable y DTO

- **DataTable**: una tabla en memoria. Es lo que enlazas a la grilla.
- **DataSet**: colección de `DataTable` + relaciones. Útil cuando un SP devuelve varias tablas.
- **DTO / clase**: objeto tipado. Es lo que usa la API moderna; en WinForms también puedes enlazar `List(Of Cliente)` a la grilla.

```vb
Public Class Cliente
    Public Property IdCliente As Integer
    Public Property Nombre As String
    Public Property Monto As Decimal
End Class

Dim lista As New List(Of Cliente)()
Dgv_Clientes.DataSource = lista
```

Si enlazas una lista y quieres que los cambios se reflejen, usa `BindingList(Of T)`.

### 9.8 Transacción (dos tablas o dos operaciones)

```vb
Using cn As New SqlConnection(cadena)
    cn.Open()
    Using tx As SqlTransaction = cn.BeginTransaction()
        Try
            Using cmd As New SqlCommand("dbo.Rcp_Cliente_Guardar", cn, tx)
                cmd.CommandType = CommandType.StoredProcedure
                ' ... parámetros ...
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New SqlCommand("dbo.Rcp_Auditoria_Insertar", cn, tx)
                cmd.CommandType = CommandType.StoredProcedure
                ' ... parámetros ...
                cmd.ExecuteNonQuery()
            End Using

            tx.Commit()
        Catch ex As Exception
            tx.Rollback()
            MessageBox.Show("No se guardó nada: " & ex.Message)
        End Try
    End Using
End Using
```

Regla: **todos** los comandos de la transacción deben recibir `cn` y `tx`.

### 9.9 Async en WinForms

Una consulta lenta congela la ventana si la ejecutas en el hilo de UI. Para una prueba, `Async/Await` con `Task.Run` es suficiente:

```vb
Private Async Sub Btn_Buscar_Click(sender As Object, e As EventArgs) Handles Btn_Buscar.Click
    Btn_Buscar.Enabled = False
    Lbl_Mensaje.Text = "Consultando..."

    Try
        Dim ds As DataSet = Await Task.Run(
            Function() objClientes.Cliente_Consultar(...))

        Dgv_Clientes.DataSource = ds.Tables("CLIENTES")
        Lbl_Mensaje.Text = "Listo."
    Catch ex As Exception
        MessageBox.Show(ex.Message)
    Finally
        Btn_Buscar.Enabled = True
    End Try
End Sub
```

Después de un `Await` vuelves al hilo de UI, así que puedes tocar controles sin `Invoke`.

### 9.10 Manejo de errores

```vb
Try
    ' ...
Catch ex As SqlException
    Select Case ex.Number
        Case 2601, 2627
            MessageBox.Show("Ya existe un registro con esa clave.")
        Case 547
            MessageBox.Show("El registro tiene datos relacionados.")
        Case Else
            MessageBox.Show("Error SQL " & ex.Number & ": " & ex.Message)
    End Select
Catch ex As Exception
    MessageBox.Show("Error: " & ex.Message)
End Try
```

No muestres el stack trace al usuario. Regístralo (`File.AppendAllText`, Event Log o Serilog).

### 9.11 `DBNull` y `Nothing`

- En SQL es `NULL`.
- En ADO.NET es `DBNull.Value`.
- En VB, una variable de referencia sin inicializar es `Nothing`.

```vb
' Formulario -> SQL
cmd.Parameters.Add("@pEmail", SqlDbType.VarChar, 100).Value =
    If(String.IsNullOrWhiteSpace(txtEmail.Text), CObj(DBNull.Value), CObj(txtEmail.Text.Trim()))

' SQL -> Formulario
If Not Convert.IsDBNull(fila("Email")) Then
    txtEmail.Text = Convert.ToString(fila("Email"))
End If
```

---

## 10. SQL Server para la prueba

### 10.1 Esquema mínimo

```sql
CREATE TABLE dbo.Estado
(
    IdEstado    INT         NOT NULL PRIMARY KEY,
    Codigo      VARCHAR(3)  NOT NULL UNIQUE,
    Descripcion VARCHAR(50) NOT NULL
);

CREATE TABLE dbo.Cliente
(
    IdCliente    INT            IDENTITY(1, 1) NOT NULL PRIMARY KEY,
    Rut          VARCHAR(12)    NOT NULL UNIQUE,
    Nombre       VARCHAR(100)   NOT NULL,
    Email        VARCHAR(100)   NULL,
    IdEstado     INT            NOT NULL REFERENCES dbo.Estado (IdEstado),
    FechaIngreso DATE           NOT NULL,
    MontoCredito DECIMAL(18, 2) NOT NULL DEFAULT (0),
    Activo       BIT            NOT NULL DEFAULT (1)
);
```

### 10.2 Consulta con filtros opcionales

```sql
CREATE OR ALTER PROCEDURE dbo.Rcp_Cliente_Consultar
    @pIdCliente  INT          = NULL,
    @pTexto      VARCHAR(100) = NULL,
    @pIdEstado   INT          = NULL,
    @pFechaDesde DATE         = NULL,
    @pFechaHasta DATE         = NULL,
    @pSoloActivos BIT         = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.IdCliente, c.Rut, c.Nombre, c.Email,
           c.IdEstado, e.Descripcion AS DescEstado,
           c.FechaIngreso, c.MontoCredito, c.Activo
    FROM dbo.Cliente AS c
    INNER JOIN dbo.Estado AS e ON e.IdEstado = c.IdEstado
    WHERE (@pIdCliente IS NULL OR c.IdCliente = @pIdCliente)
      AND (@pIdEstado IS NULL OR c.IdEstado = @pIdEstado)
      AND (@pFechaDesde IS NULL OR c.FechaIngreso >= @pFechaDesde)
      AND (@pFechaHasta IS NULL OR c.FechaIngreso <= @pFechaHasta)
      AND (@pSoloActivos = 0 OR c.Activo = 1)
      AND (@pTexto IS NULL
           OR c.Rut LIKE '%' + @pTexto + '%'
           OR c.Nombre LIKE '%' + @pTexto + '%')
    ORDER BY c.IdCliente;
END;
```

> `LIKE '%texto%'` no usa índice por prefijo. Para una prueba con pocos registros está bien; en producción se usan búsquedas de texto completo o índices especializados.

### 10.3 Insertar o actualizar con el mismo SP

```sql
CREATE OR ALTER PROCEDURE dbo.Rcp_Cliente_Guardar
    @pIdCliente    INT = 0,
    @pRut          VARCHAR(12),
    @pNombre       VARCHAR(100),
    @pEmail        VARCHAR(100) = NULL,
    @pIdEstado     INT,
    @pFechaIngreso DATE,
    @pMontoCredito DECIMAL(18, 2) = 0,
    @pActivo       BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @pIdCliente = 0
    BEGIN
        INSERT INTO dbo.Cliente (Rut, Nombre, Email, IdEstado, FechaIngreso, MontoCredito, Activo)
        VALUES (@pRut, @pNombre, NULLIF(@pEmail, ''), @pIdEstado, @pFechaIngreso, @pMontoCredito, @pActivo);

        SET @pIdCliente = CAST(SCOPE_IDENTITY() AS INT);
    END
    ELSE
    BEGIN
        UPDATE dbo.Cliente
           SET Rut = @pRut, Nombre = @pNombre, Email = NULLIF(@pEmail, ''),
               IdEstado = @pIdEstado, FechaIngreso = @pFechaIngreso,
               MontoCredito = @pMontoCredito, Activo = @pActivo
         WHERE IdCliente = @pIdCliente;

        IF @@ROWCOUNT = 0
            THROW 50001, 'El cliente ya no existe.', 1;
    END

    SELECT @pIdCliente AS IdCliente;
END;
```

### 10.4 Paginación

```sql
SELECT IdCliente, Nombre, MontoCredito
FROM dbo.Cliente
ORDER BY IdCliente
OFFSET (@pPagina - 1) * @pTamano ROWS
FETCH NEXT @pTamano ROWS ONLY;
```

`OFFSET/FETCH` exige `ORDER BY`. Para el total, devuelve `COUNT(*)` en un segundo result set (o usa `COUNT(*) OVER()`).

### 10.5 Índices

- **Clustered**: define el orden físico de la tabla. Normalmente la PK.
- **Nonclustered**: estructura aparte con punteros a las filas. Ideal para filtros y joins.
- **Covering index**: incluye todas las columnas que necesita la consulta (`INCLUDE`) y evita ir a la tabla.

```sql
CREATE INDEX IX_Cliente_FechaIngreso
    ON dbo.Cliente (FechaIngreso)
    INCLUDE (IdEstado, MontoCredito, Activo);
```

Para ver el efecto:

```sql
SET STATISTICS IO ON;
SELECT IdCliente, MontoCredito
FROM dbo.Cliente
WHERE FechaIngreso >= DATEADD(DAY, -30, GETDATE());
SET STATISTICS IO OFF;
```

### 10.6 Buenas prácticas que evalúan

- Parámetros, nunca concatenar: `WHERE Nombre = @nombre`.
- Evitar `SELECT *`: pide solo las columnas.
- `SET NOCOUNT ON` en SP.
- `TRY/CATCH` + `THROW` para errores de negocio.
- `SET XACT_ABORT ON` si hay transacciones.
- No usar funciones sobre columnas indexadas: `WHERE YEAR(Fecha) = 2026` impide el índice; usa un rango.
- `EXISTS` en vez de `IN` cuando la subconsulta puede tener NULL.
- No borrar físicamente si hay historial: `Activo = 0` (borrado lógico).
- Permisos mínimos: el usuario de la app no debe ser `sa`.

---

## 11. Consumir una API REST desde WinForms

El cargo pide APIs REST, JSON y autenticación. Aunque la prueba sea de escritorio, puede aparecer una integración.

Agrega referencias: `System.Net.Http`, `System.Web.Extensions` (trae `JavaScriptSerializer`).

```vb
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports System.Web.Script.Serialization

Public Class ClienteApi
    Public Property IdCliente As Integer
    Public Property Nombre As String
End Class

Private Async Sub Btn_Api_Click(sender As Object, e As EventArgs) Handles Btn_Api.Click
    ' .NET Framework antiguo: fuerza TLS 1.2
    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12

    Using http As New HttpClient()
        http.Timeout = TimeSpan.FromSeconds(30)
        http.DefaultRequestHeaders.Authorization =
            New System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "TOKEN_AQUI")

        Try
            Dim respuesta As HttpResponseMessage =
                Await http.GetAsync("https://api.ejemplo.cl/v1/clientes")

            respuesta.EnsureSuccessStatusCode()

            Dim json As String = Await respuesta.Content.ReadAsStringAsync()
            Dim ser As New JavaScriptSerializer()
            Dim lista As List(Of ClienteApi) = ser.Deserialize(Of List(Of ClienteApi))(json)

            Dgv_Api.DataSource = lista
        Catch ex As Exception
            MessageBox.Show("Error al llamar la API: " & ex.Message)
        End Try
    End Using
End Sub
```

POST con JSON:

```vb
Dim cuerpo As New With {.nombre = "Ana", .monto = 1000}
Dim json As String = New JavaScriptSerializer().Serialize(cuerpo)
Dim contenido As New StringContent(json, Encoding.UTF8, "application/json")
Dim respuesta As HttpResponseMessage = Await http.PostAsync("https://api.ejemplo.cl/v1/clientes", contenido)
```

Puntos que conviene mencionar:

- `HttpClient` se reutiliza; no lo crees por cada clic (se agotan los sockets).
- 2xx = éxito, 4xx = error del cliente (400 validación, 401/403 auth, 404 no existe, 409 conflicto), 5xx = error del servidor.
- GET no cambia datos; POST crea; PUT actualiza completo; PATCH parcial; DELETE elimina.
- El token va en `Authorization: Bearer ...`, nunca en la URL.
- En .NET moderno se usa `System.Net.Http.Json` o `System.Text.Json`.

---

## 12. Recetas express

### 12.1 Checklist CRUD en 12 pasos

1. Crear tabla con PK identity y `UNIQUE` en la clave natural (RUT, código).
2. Crear SP de consulta con filtros opcionales.
3. Crear SP de guardar (insert/update con `@pId = 0`).
4. Crear SP de eliminar (con `OUTPUT` de filas).
5. Crear `ClsConexion` (cadena desde `App.config`).
6. Crear `ClsEntidad` con métodos `Consultar`, `Guardar`, `Eliminar`.
7. En el formulario, `ConfigurarGrilla()` con columnas a mano.
8. `CargarCombos()`.
9. `Buscar()`: validar fechas → llamar clase → `DataSource`.
10. `SelectionChanged`: cargar detalle.
11. `Guardar`: validar → llamar clase → `Buscar()` → seleccionar por ID.
12. `Eliminar`: confirmar → llamar clase → `Buscar()`.

### 12.2 Refrescar manteniendo filtros

No dupliques la consulta: guarda los filtros en variables o lee los controles dentro de `Buscar()`. Después de guardar o eliminar, llama al mismo `Buscar()`.

### 12.3 Seleccionar el registro guardado

```vb
Buscar()
SeleccionarFila(id)
```

### 12.4 Confirmar eliminación

```vb
Dim r As DialogResult = MessageBox.Show(
    "¿Eliminar el registro?",
    "Confirmar",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question,
    MessageBoxDefaultButton.Button2)

If r <> DialogResult.Yes Then Exit Sub
```

### 12.5 Mostrar errores sin MessageBox

`StatusStrip`:

```vb
Lbl_Mensaje.Text = "No se pudo guardar: " & mensaje
Lbl_Mensaje.ForeColor = Color.Firebrick
```

### 12.6 Leer configuración

```vb
Imports System.Configuration

Dim valor As String = ConfigurationManager.AppSettings("MiClave")
```

### 12.7 Registrar un error en un archivo

```vb
Imports System.IO

File.AppendAllText("error.log",
    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & " - " & ex.ToString() & vbCrLf)
```

### 12.8 Login simple (sin guardar la clave en texto plano)

En una prueba no implementes criptografía casera. Explica:

- La clave se guarda con **hash + salt** (BCrypt, PBKDF2, Argon2).
- Se compara el hash, nunca se desencripta.
- La sesión se maneja con token o variable de sesión.
- Nunca `SELECT * FROM Usuario WHERE clave = @clave`.

---

## 13. Errores frecuentes

| Error / síntoma | Causa | Solución |
| --- | --- | --- |
| `El índice está fuera del intervalo` | Nombre de columna/celda mal escrito | Revisa `Columns("...")` y `Cells("...")` |
| `No se puede convertir DBNull.Value en String` | NULL en la base | `Convert.IsDBNull` o `If(valor Is DBNull.Value, "", valor)` |
| `La operación no es válida` en grilla con combo | Valor que no está en el catálogo | Revisa `ValueMember`; maneja `DataError` |
| Aparecen columnas duplicadas | `AutoGenerateColumns = True` + columnas manuales | Ponlo en `False` antes del `DataSource` |
| El checkbox no se guarda | Falta `CommitEdit` / `EndEdit` | Usa `CurrentCellDirtyStateChanged` |
| `La conexión no se ha inicializado` | Falta `cn.Open()` | Abre antes de ejecutar el comando |
| `Conversion failed when converting the varchar...` | Tipo o formato de parámetro | Declara `SqlDbType` correcto; fechas con `Date` |
| `String or binary data would be truncated` | Texto más largo que la columna | Ajusta tamaño en tabla o valida `MaxLength` |
| `Cannot access a disposed object` | Usaste un control/conexión después del `Using`/`Dispose` | Mantén vivo lo que necesitas; no cierres antes |
| `Cross-thread operation not valid` | Tocaste UI desde otro hilo | `Invoke`/`Await` (vuelve al hilo de UI) |
| El diseñador no abre | Falta una DLL (por ejemplo ComponentOne) | Elimina la referencia o usa controles nativos |
| `No se puede enlazar a la propiedad...` | `DataPropertyName` no existe en el origen | Usa el alias exacto del `SELECT` |
| La grilla no muestra nada pero el SP devuelve filas | `DataSource` asignado antes de columnas o alias distinto | Revisa `DataPropertyName` y el nombre de la tabla |

### Depuración rápida en Visual Studio

- **F9**: breakpoint.
- **F10 / F11**: paso a paso / entrar al método.
- **F5**: continuar.
- **Watch** e **Immediate Window**: inspeccionar `ds.Tables(0).Rows.Count`, `cmd.Parameters("@pId").Value`.
- **Pila de llamadas**: quién llamó a quién.
- **Excepciones**: `Debug → Windows → Exception Settings` para cortar en la primera excepción.
- En SQL: `SET STATISTICS IO ON`, plan de ejecución, `SELECT` manual con los mismos parámetros.

---

## 14. Si la prueba termina siendo web o Blazor

El 80% de lo aprendido se traslada:

| WinForms | Blazor |
| --- | --- |
| Formulario | Componente `.razor` |
| `Button_Click` | `@onclick="Metodo"` |
| `TextBox.Text` | `@bind="modelo.Nombre"` |
| `ComboBox` | `<select @bind="modelo.IdEstado">` |
| `DataGridView` | `<table>` + `@foreach` |
| `Form_Load` | `OnInitializedAsync` |
| `ClsClientes` | Servicio inyectado (`@inject`) |
| `MessageBox` | Validación + mensaje en pantalla |

Y la capa de datos sigue igual: `SqlConnection`, parámetros, SP, transacciones. Si la web llama a una API, el patrón es DTO + `HttpClient` + JSON.

Lo que no cambia:

- SQL parametrizado.
- Validar en servidor.
- Separar UI / lógica / datos.
- Transacciones.
- Índices y consultas legibles.
- Git y documentación.

---

## Cierre

Si tienes 5 minutos antes de entrar, repite este guion mental:

1. Tabla y SP con parámetros.
2. Clase de datos con `Using`.
3. Grilla con columnas a mano y `DataSource`.
4. Combo con `ValueMember`/`DisplayMember`.
5. Validación con `ErrorProvider`.
6. Guardar → recargar → seleccionar.
7. Eliminar con confirmación.
8. Explicar por qué cada cosa está donde está.

Eso es una prueba técnica aprobada.
