# Torpedo VB.NET + WinForms

Material de repaso para una prueba técnica presencial de **VB.NET**, con controles **nativos de Visual Studio** (sin ComponentOne), SQL Server y el patrón de capas que se usa en aplicaciones de escritorio empresariales.

Esta carpeta es independiente del Panel Financiero: vive en el mismo repositorio para tenerla siempre a mano, incluso si abres el repo desde otro computador.

![FormClientes: grilla nativa con datos y panel de detalle](docs/img/form-clientes.png)

## Qué hay aquí

| Ruta | Qué es |
| --- | --- |
| `TorpedoVbNet.sln` | Solución Visual Studio 2022, VB.NET, .NET Framework 4.8 |
| `TorpedoVbNet/FormClientes.vb` | Formulario CRUD completo: filtros, grilla, detalle, guardar y eliminar |
| `TorpedoVbNet/FormControles.vb` | Catálogo vivo de ComboBox, TextBox, MaskedTextBox, RadioButton, CheckBox, ErrorProvider y DataGridView con columna combo |
| `TorpedoVbNet/Datos/ClsConexion.vb` | Conexión, transacción y `Dispose` |
| `TorpedoVbNet/Datos/ClsClientes.vb` | Formulario → clase → stored procedure → `DataSet`/`DataTable` |
| `TorpedoVbNet/Datos/ClsCatalogos.vb` | Catálogo para llenar combos |
| `sql/` | Esquema, datos ficticios y procedimientos almacenados |
| `docs/TORPEDO.md` | **La chuleta**: recetas de grilla, combos, validaciones, ADO.NET y SQL |
| `docs/PREGUNTAS-ENTREVISTA.md` | Preguntas típicas con respuestas cortas |

## Requisitos

- Visual Studio 2022 con la carga de trabajo **Desarrollo de escritorio de .NET**.
- **.NET Framework 4.8** (viene con Windows 10/11; el targeting pack se instala con Visual Studio).
- SQL Server Express (`.\SQLEXPRESS`), LocalDB o SQL Server en Docker.

Comprueba la base:

```powershell
sqlcmd -S .\SQLEXPRESS -E -C -Q "SELECT @@VERSION"
```

## Levantarlo en 3 pasos

### 1. Crear la base

```powershell
.\vbnet-torpedo\sql\crear-bd.ps1
```

Si PowerShell bloquea scripts:

```powershell
powershell -ExecutionPolicy Bypass -File .\vbnet-torpedo\sql\crear-bd.ps1
```

Con LocalDB:

```powershell
.\vbnet-torpedo\sql\crear-bd.ps1 -Servidor "(localdb)\MSSQLLocalDB"
```

Luego cambia `Server=.\SQLEXPRESS` por `Server=(localdb)\MSSQLLocalDB` en `TorpedoVbNet/App.config`.

### 2. Abrir la solución

Abre `vbnet-torpedo/TorpedoVbNet.sln` en Visual Studio 2022.

### 3. Ejecutar

Presiona **F5**. El formulario principal es `FormClientes`.

> El botón **Ejemplos** abre `FormControles`, con el catálogo de controles nativos.

## Recorrido rápido

1. **Filtros**: texto (RUT o nombre), estado, rango de fechas y "solo activos".
2. **Buscar**: ejecuta `Rcp_Cliente_Consultar` con parámetros. Los filtros viajan a SQL; no se filtra en memoria.
3. **Grilla**: `DataGridView` con columnas definidas a mano, checkbox de selección, moneda y fecha formateadas, y monto destacado en verde sobre $2.000.000.
4. **Detalle**: al seleccionar una fila se cargan los controles de la derecha.
5. **Nuevo / Guardar / Eliminar**: el mismo procedimiento `Rcp_Cliente_Guardar` inserta (ID 0) o actualiza (ID > 0).
6. **Ejemplos**: combos enlazados y manuales, validaciones, radio buttons, `MessageBox` y una grilla con columna `DataGridViewComboBoxColumn`.

## Si en la prueba te piden...

| Te piden | Dónde mirar |
| --- | --- |
| Grilla que liste datos | `ConfigurarGrilla` y `AgregarColumnaTexto` en `FormClientes.vb` |
| Columna checkbox | `colSel` en `ConfigurarGrilla` + `AgregarColumnaSeleccion` |
| Llenar un combo desde SQL | `CargarEstados` y `ClsCatalogos.Estado_Listar` |
| Combo con "(Todos)" | `CargarEstados` (fila con `IdEstado = 0`) |
| Validar campos | `ValidarDatos` + `ErrorProvider` |
| Llamar un SP con parámetros | `ClsClientes.Cliente_Consultar` |
| Insertar y obtener el ID | `ClsClientes.Cliente_Guardar` |
| Eliminar y saber si borró | `ClsClientes.Cliente_Eliminar` (parámetro OUTPUT) |
| Transacción | `ClsConexion.IniciarTransaccion` y la receta en `TORPEDO.md` |
| SQL directo sin SP | `Cliente_Consultar_SinSp` |
| Exportar la grilla | Receta CSV en `TORPEDO.md` |
| Consumir una API REST | Receta `HttpClient` en `TORPEDO.md` |

## Antes de la prueba

Lee en este orden:

1. `docs/TORPEDO.md`, secciones 0 a 3 (grilla) y 8 (ADO.NET).
2. `docs/PREGUNTAS-ENTREVISTA.md`.
3. Abre el formulario, rompe algo (cambia un alias, un parámetro, un tipo) y arréglalo con breakpoints.

> En la prueba puedes usar internet, pero **no IA**. Este material es para estudiar y tener los patrones frescos; el código de la prueba lo escribes y lo explicas tú. La ventaja real es saber dónde está cada cosa y por qué.
