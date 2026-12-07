# Preguntas de entrevista (VB.NET / .NET / SQL)

Respuestas cortas, pensadas para decirlas en voz alta sin sonar a Wikipedia. La idea es **contexto → decisión → consecuencia**.

## 1. VB.NET y .NET

**¿Por qué VB.NET y no C#?**
"Es el lenguaje con el que mantuve sistemas empresariales y me permite leer y modificar código legacy rápido. La plataforma es la misma: .NET, ADO.NET, SQL Server. Si el equipo migra a C#, la lógica y la arquitectura se mantienen."

**¿Qué diferencia hay entre .NET Framework y .NET moderno?**
".NET Framework 4.8 es Windows-only y recibe solo mantenimiento. .NET 8/9 es multiplataforma, con mejor rendimiento, despliegue side-by-side y evolución activa. En VB.NET, .NET moderno está enfocado en migración; para desarrollo nuevo el equipo suele usar C#."

**¿Qué es el CLR?**
"El runtime que ejecuta el código administrado: compila a IL, maneja memoria (GC), excepciones, tipos y seguridad. VB.NET y C# compilan al mismo IL."

**¿Value type vs reference type?**
"Value types (`Integer`, `Date`, `Decimal`, `Structure`) viven en el stack o dentro del objeto y se copian al asignar. Reference types (`Class`, `String`, `DataTable`) viven en el heap y comparten referencia. `String` es reference type pero inmutable."

**¿Qué hace `Option Strict On`?**
"Obliga a conversiones explícitas y prohíbe enlaces tardíos. Evita errores en tiempo de ejecución y hace el código más predecible. En la solución está activado."

**¿`ByVal` vs `ByRef`?**
"`ByVal` pasa una copia (para clases, copia la referencia). `ByRef` pasa la dirección y permite modificar la variable del llamador. En la solución uso `ByRef pMensaje` para devolver el estado sin envolver todo en Try/Catch."

**¿Qué es `Using`?**
"Un bloque que garantiza `Dispose` al salir, incluso con excepción. Se usa con conexiones, comandos, readers, transacciones y streams."

**¿Qué es el garbage collector?**
"Administra la memoria de objetos administrados. Libera lo que ya no tiene referencias. No libera recursos nativos: para eso están `Dispose`/`Using`."

**¿Async/Await para qué?**
"Para no bloquear el hilo de UI mientras espera I/O (SQL, HTTP, archivos). En WinForms, después del `Await` se vuelve al hilo de UI y se pueden tocar controles."

**¿`StringBuilder` vs concatenar en un loop?**
"`String` es inmutable: cada concatenación crea un objeto. En loops grandes se usa `StringBuilder`."

## 2. ADO.NET

**¿`DataSet` vs `DataTable` vs `DataReader`?**
"`DataTable` es una tabla en memoria; `DataSet` es un conjunto de tablas con relaciones; `DataReader` es un cursor de solo avance y solo lectura, más rápido y con menos memoria. Para llenar una grilla uso `DataAdapter` + `DataTable`/`DataSet`; para procesar millones de filas, `DataReader`."

**¿`ExecuteNonQuery`, `ExecuteScalar`, `ExecuteReader`?**
"`ExecuteNonQuery` para INSERT/UPDATE/DELETE (devuelve filas afectadas, salvo `NOCOUNT ON`), `ExecuteScalar` para un único valor (por ejemplo el ID generado), `ExecuteReader` para recorrer filas."

**¿Cómo evitas inyección SQL?**
"Con parámetros (`SqlParameter`) y procedimientos almacenados. Nunca concateno texto del usuario. Además valido tipos y largos."

**¿Por qué declarar `SqlDbType` y tamaño?**
"Para que SQL reciba el tipo correcto, no convierta implícitamente y pueda usar índices. `AddWithValue` a veces infiere `NVarChar` cuando la columna es `VarChar`."

**¿Qué es el connection pooling?**
"ADO.NET reutiliza conexiones físicas. Abrir/cerrar una `SqlConnection` no crea una conexión nueva cada vez: vuelve al pool. Por eso se abre tarde y se cierra pronto con `Using`."

**¿Cómo manejas NULL?**
"En SQL es `NULL`; en ADO.NET `DBNull.Value`; en VB `Nothing` para referencias. Al enviar uso `DBNull.Value`; al leer uso `Convert.IsDBNull`."

**¿Cómo haces una transacción?**
"`cn.BeginTransaction()`, paso `cn` y `tx` a cada comando, y hago `Commit` o `Rollback` en `Try/Catch`. Si hay un error, no se graba nada."

**¿Qué es un deadlock?**
"Dos sesiones se bloquean mutuamente esperando recursos. Se previene accediendo a las tablas en el mismo orden, manteniendo transacciones cortas, usando índices y el nivel de aislamiento adecuado. SQL puede elegir una víctima y lanzar el error 1205."

**¿Qué niveles de aislamiento conoces?**
"`READ UNCOMMITTED`, `READ COMMITTED` (default), `REPEATABLE READ`, `SERIALIZABLE` y `SNAPSHOT`. Más aislamiento = más bloqueo o versiones; se elige según la regla de negocio."

## 3. SQL Server

**¿Clustered vs nonclustered?**
"Clustered define el orden físico y es única por tabla (normalmente la PK). Nonclustered es una estructura aparte con referencias a las filas; sirve para búsquedas y joins."

**¿Qué es un covering index?**
"Un índice que incluye todas las columnas que necesita la consulta (`INCLUDE`), evitando ir a la tabla. Mejora lecturas, pero cuesta espacio y escrituras."

**¿Por qué `WHERE YEAR(Fecha) = 2026` es malo?**
"Porque aplica una función a la columna y SQL no puede usar el índice de forma eficiente. Se reemplaza por un rango: `Fecha >= '2026-01-01' AND Fecha < '2027-01-01'`."

**¿Cómo paginas?**
"`ORDER BY ... OFFSET @offset ROWS FETCH NEXT @tamano ROWS ONLY`, con `@offset = (@pagina - 1) * @tamano`. Para el total, `COUNT(*)`."

**¿`IN` vs `EXISTS`?**
"`EXISTS` suele ser mejor cuando solo importa si hay coincidencia y evita problemas con NULL. `IN` es cómodo para listas pequeñas."

**¿Cómo optimizas una consulta lenta?**
"Miro el plan de ejecución, `SET STATISTICS IO/TIME`, índices, cantidad de filas, si hay scans, conversiones implícitas, funciones sobre columnas, y si el filtro se aplica antes o después del join."

**¿Qué hace `SET NOCOUNT ON`?**
"Evita enviar el mensaje de filas afectadas. Reduce tráfico y evita que `ExecuteNonQuery` devuelva valores inesperados."

**¿`TRUNCATE` vs `DELETE`?**
"`TRUNCATE` vacía la tabla rápido, reinicia identity y no dispara triggers; no permite `WHERE`. `DELETE` permite filtro, dispara triggers y registra fila a fila."

## 4. WinForms y grillas

**¿`DataGridView` vs `C1TrueDBGrid`?**
"`DataGridView` es nativo; `C1TrueDBGrid`/`C1FlexGrid` son ComponentOne. La lógica es similar: `DataSource`, columnas, formato. La diferencia está en propiedades y en que ComponentOne requiere licencia/DLL."

**¿Cómo llenas una grilla?**
"`AutoGenerateColumns = False`, defino columnas con `DataPropertyName`, y asigno un `DataTable` o `List(Of T)` al `DataSource`."

**¿Cómo lees la fila seleccionada?**
"`CurrentRow.Cells("Nombre").Value`, convirtiendo con `Convert.ToString`/`ToInt32` y revisando `DBNull`."

**¿Cómo haces un checkbox en la grilla?**
"Agrego una columna booleana a la tabla (`SEL`) y una `DataGridViewCheckBoxColumn` con `DataPropertyName = "SEL"`. Para que el cambio se registre al hacer clic, uso `CommitEdit` en `CurrentCellDirtyStateChanged`."

**¿Cómo manejas errores de una columna combo?**
"El `DataError` se maneja con `e.ThrowException = False`. La causa habitual es un valor que no existe en el catálogo o un `ValueMember` mal configurado."

**¿Cómo actualizas la grilla después de guardar?**
"Vuelvo a ejecutar la consulta con los mismos filtros y selecciono el ID guardado. Es más simple y evita inconsistencias."

**¿Cómo evitas que la UI se congele?**
"Async/Await para I/O, o `Task.Run` si la operación es síncrona. También `Cursor = Cursors.WaitCursor` para dar feedback."

## 5. APIs REST y seguridad

**¿Qué es REST?**
"Un estilo de arquitectura sobre HTTP: recursos identificados por URL, métodos estándar (GET, POST, PUT, PATCH, DELETE), sin estado entre llamadas y respuestas normalmente JSON."

**¿Qué significan 200, 201, 204, 400, 401, 403, 404, 409, 500?**
"200 OK, 201 creado, 204 sin contenido, 400 petición inválida, 401 no autenticado, 403 sin permiso, 404 no existe, 409 conflicto de estado, 500 error del servidor."

**¿GET vs POST vs PUT vs PATCH?**
"GET lee, POST crea, PUT reemplaza completo, PATCH modifica parcial, DELETE elimina. GET y PUT/DELETE deberían ser idempotentes."

**¿Cómo autenticas una API?**
"Con un token Bearer (JWT) en `Authorization`. El token se valida en el servidor, tiene expiración y claims. Las claves se guardan con hash, nunca en texto plano."

**¿Qué es JWT?**
"Un token firmado con header, payload y firma. No está cifrado: no pongas datos sensibles en el payload. Se valida la firma y la expiración."

**¿Cómo evitas exponer secretos?**
"Van en configuración/secretos del entorno, no en el repositorio. Usuario de base de datos con permisos mínimos. HTTPS. Logs sin datos sensibles."

**¿Qué es CORS?**
"Una política del navegador que permite o bloquea llamadas entre dominios. En escritorio no aplica; en web se configura en el servidor."

## 6. Git, SVN, IIS

**¿Git vs SVN?**
"Git es distribuido: cada clon tiene historia completa, ramas baratas y merges locales. SVN es centralizado: hay un servidor y cada operación depende de la red. En ambos el flujo es actualizar, cambiar, revisar diferencias, commit."

**Comandos Git que debes saber de memoria:**

```bash
git status
git diff
git add .
git commit -m "mensaje"
git switch -c feature/algo
git switch main
git merge feature/algo
git pull --rebase
git log --oneline --graph --decorate
git stash
```

**SVN básico:**

```bash
svn status
svn update
svn diff
svn commit -m "mensaje"
svn revert archivo
```

**¿Qué es IIS?**
"El servidor web de Windows. Una aplicación .NET se publica en un sitio o aplicación virtual, corre en un Application Pool con un usuario, y usa `web.config`. Para WinForms no aplica; para ASP.NET/Blazor Server sí."

**¿Qué revisas si una app no parte en IIS?**
"Application Pool detenido o con versión incorrecta, permisos del usuario sobre la carpeta, `web.config`, cadena de conexión, puerto/SSL, logs del Event Viewer y stdout."

## 7. Blazor y modernización

**¿Qué es Blazor?**
"Un framework de .NET para UI web con componentes. **Blazor Server** ejecuta la lógica en el servidor y se comunica por SignalR; **Blazor WebAssembly** ejecuta .NET en el navegador."

**¿Cuándo usarías cada uno?**
"Server para aplicaciones internas con buena conectividad y acceso directo a BD; WASM para cargas distribuidas y funcionamiento más cliente. Server tiene mejor arranque y menos tamaño; WASM escala mejor en usuarios."

**¿Cómo modernizarías un sistema legacy?**
"Primero entender el dominio y las reglas; luego encapsular la lógica en servicios/clases, agregar pruebas donde se pueda, migrar por partes (strangler pattern), mantener la base y los datos, y recién después cambiar la UI o el framework."

**¿Qué te gustaría aprender acá?**
"Blazor y APIs modernas, sin perder la base de SQL y negocio. Me interesa participar en la modernización de sistemas legacy con entregas graduales y seguras."

## 8. Preguntas de comportamiento

Prepara una respuesta con **situación → acción → resultado**:

- **Un error en producción:** "Prioricé contener el impacto, revisé logs y datos, comuniqué un estado honesto, corregí la causa y dejé una prueba o alerta para que no volviera."
- **Un desacuerdo técnico:** "Separé el problema de las personas, comparé opciones con datos (rendimiento, mantenimiento, plazo) y propuse una decisión con criterio. Si no había consenso, escalé con contexto, no con queja."
- **Trabajo bajo presión:** "Dividí en entregables, comuniqué riesgos temprano, prioricé lo que desbloqueaba al resto y evité prometer lo que no podía cumplir."
- **Un compañero con menos experiencia:** "Le expliqué el porqué, no solo el cómo; revisé su código con ejemplos y lo dejé tomar decisiones pequeñas."
- **Algo que no sabes:** "Lo digo, propongo cómo investigarlo y doy un plazo. No invento."

## 9. Ejercicio: explicar el flujo de una consulta

Te pueden pedir que expliques tu propio código. Este es el guion de la solución:

1. El usuario completa filtros y presiona **Buscar**.
2. `FormClientes.Buscar()` valida fechas y arma un `Integer?` para el estado (Nothing = todos).
3. Llama a `ClsClientes.Cliente_Consultar(...)` pasando los filtros y un `ByRef` para el mensaje.
4. `ClsClientes` abre `ClsConexion`, crea un `SqlCommand` con `CommandType.StoredProcedure` y agrega parámetros tipados (`DBNull.Value` cuando no hay filtro).
5. `SqlDataAdapter.Fill` ejecuta `Rcp_Cliente_Consultar` y llena un `DataSet` con la tabla `CLIENTES`.
6. El formulario agrega la columna `SEL`, enlaza el `DataTable` al `DataGridView` y limpia el detalle.
7. Al seleccionar una fila, `SelectionChanged` copia los valores a los controles.
8. **Guardar** valida, llama a `Rcp_Cliente_Guardar` (ID 0 inserta, ID > 0 actualiza), recibe el ID con `ExecuteScalar`, vuelve a buscar y selecciona la fila.
9. **Eliminar** confirma, llama a `Rcp_Cliente_Eliminar` con un parámetro `OUTPUT`, revisa las filas afectadas y refresca.

Si puedes explicar eso sin mirar el código, la prueba está ganada.

## 10. Preguntas que puedes hacer tú

- ¿Cómo está dividida la arquitectura actual: capas, servicios, base?
- ¿Qué porcentaje es mantenimiento legacy y qué porcentaje desarrollo nuevo?
- ¿Cómo manejan ramas y despliegues? ¿Git o SVN? ¿CI/CD?
- ¿Qué versión de .NET y SQL Server usan?
- ¿Cómo son las pruebas y los ambientes (dev, QA, producción)?
- ¿Qué esperan de este cargo en los primeros 3 y 6 meses?
- ¿Cómo es la rotación de guardias o soporte?

Preguntar demuestra interés y te ayuda a decidir si el lugar te sirve.
