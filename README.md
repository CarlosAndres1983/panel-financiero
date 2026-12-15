# Panel Financiero

Aplicación full stack para la gestión de **propuestas de inversión** y **operaciones de cuentas**, con datos sintéticos. Reproduce flujos de back office financiero: evaluación y resolución de propuestas, consulta de movimientos, indicadores operacionales y auditoría de acciones.

![CI](https://github.com/CarlosAndres1983/panel-financiero/actions/workflows/ci.yml/badge.svg)
![.NET](https://img.shields.io/badge/.NET-9-512BD4)
![Angular](https://img.shields.io/badge/Angular-21-DD0031)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC2927)

![Dashboard](docs/img/dashboard.png)

## Funcionalidades

- **Dashboard** con saldos consolidados, propuestas pendientes, movimientos del día, serie de 7 días y distribución por estado.
- **Bandeja de propuestas** con filtros por fecha, estado y texto, paginación en servidor, detalle lateral y resolución con comentario.
- **Operaciones de cuentas**: créditos y débitos con filtros, resumen del período en CLP y paginación en servidor.
- **Resolución transaccional**: aprobación/rechazo con bloqueo `UPDLOCK`, validación de estado y auditoría en la misma transacción. Un segundo intento responde `409`.
- **API REST documentada** con Swagger/OpenAPI.
- **Datos sintéticos deterministas**: 24 clientes, 40 cuentas, 600 propuestas y 2.000 movimientos, generados relativos a la fecha actual.
- **CI** con GitHub Actions: compilación de la API, build del frontend y pruebas en cada push.

| Bandeja de propuestas |
| --- |
| ![Propuestas](docs/img/propuestas.png) |

## Stack

| Capa | Tecnología |
| --- | --- |
| Frontend | Angular 21, standalone components, signals, TypeScript, CSS propio (sin librerías de UI) |
| Backend | ASP.NET Core 9, Minimal APIs, Dapper 2.1 |
| Base de datos | SQL Server Express 2022 (o LocalDB / Docker), autenticación Windows |
| Documentación API | Swagger / OpenAPI (Swashbuckle) |
| Pruebas | Vitest (frontend), verificación manual con Swagger y archivo `.http` |
| Infraestructura | GitHub Actions (CI), Docker Compose opcional |

El acceso a datos usa **Dapper con SQL explícito**, no Entity Framework: el proyecto prioriza consultas controladas, paginación en base de datos y visibilidad del SQL ejecutado.

## Arquitectura

La aplicación se compone de tres procesos independientes:

```text
Navegador (Angular)  →  API (ASP.NET Core)  →  SQL Server
   componentes            endpoints + Dapper       tablas y vistas
```

- **Organización por feature** (vertical slices): cada dominio tiene su carpeta en `api/Panel.Api/Features/` y su carpeta en `web/src/app/features/`.
- **Consultas y paginación en SQL** con `OFFSET/FETCH`; el navegador recibe solo la página solicitada.
- **Vistas de lectura** (`vwPropuestaDetalle`, `vwOperacionDetalle`) concentran los joins para evitar duplicarlos en cada endpoint.
- **Transacciones** con `UPDLOCK` y auditoría atómica en la resolución de propuestas.
- **Montos en CLP** para totales del dashboard y de operaciones, con tipo de cambio fijo de demo (1 USD = 950 CLP); cada fila conserva su moneda original.

El detalle técnico, el flujo completo de una petición y la guía de depuración capa por capa están en **[`docs/ARQUITECTURA.md`](docs/ARQUITECTURA.md)**.

### Flujo de una consulta

```mermaid
sequenceDiagram
    participant U as Usuario
    participant A as Angular
    participant P as Proxy 4200
    participant API as API 5080
    participant D as Dapper
    participant S as SQL Server

    U->>A: Aplica filtros
    A->>P: GET /api/operaciones?fechaDesde=...
    P->>API: Reenvía a localhost:5080
    API->>API: Valida fechas, tipo y paginación
    API->>D: QueryMultipleAsync (resumen + página)
    D->>S: SELECT ... FROM vwOperacionDetalle
    S-->>D: Filas
    D-->>API: DTOs
    API-->>A: JSON { items, total, pagina, resumen }
    A-->>U: Signals actualizan tabla y KPIs
```

## Estructura

```text
panel-financiero/
  PanelFinanciero.sln        Solución Visual Studio (API)
  api/
    Panel.Api/
      Comun/                 Utilidades (parseo de fechas)
      Data/                  Fábrica de conexiones ADO.NET
      Features/
        Dashboard/           KPIs y serie de 7 días
        Propuestas/          Bandeja, estados y resolución transaccional
        Operaciones/         Movimientos de cuentas y resumen
      Program.cs             Arranque, Swagger, CORS, health
      Panel.Api.http         Peticiones de ejemplo
  sql/
    001_esquema.sql          Tablas, índices y vistas
    002_datos_prueba.sql     Datos sintéticos (idempotente)
    003_consultas_ejemplo.sql Consultas de análisis (CTE, window functions)
  web/
    src/app/core/            Modelos, servicios HTTP, interceptor de errores
    src/app/layout/          Sidebar y layout general
    src/app/features/        Dashboard, Propuestas y Operaciones
    src/app/shared/          Pipes y componentes compartidos
  docs/
    ARQUITECTURA.md          Arquitectura, flujo y guía de depuración
    img/                     Capturas
  scripts/
    crear-bd.ps1             Crea la base y carga datos
    levantar.ps1             Levanta API + Angular
    detener.ps1              Detiene ambos servicios
  docker-compose.yml         SQL Server + carga automática (opcional)
  .github/workflows/ci.yml   Build y pruebas en cada push
```

## Requisitos

- .NET SDK **9**
- Node.js **20.19+, 22.12+ o 24** y npm
- SQL Server Express con instancia `.\SQLEXPRESS` (probado con SQL Server 2025 Express)
- Opcional: `sqlcmd`, SSMS o Azure Data Studio

```powershell
dotnet --version
node --version
npm --version
sqlcmd -S .\SQLEXPRESS -E -Q "SELECT @@VERSION"
```

## Puesta en marcha

### 1. Base de datos

```powershell
.\scripts\crear-bd.ps1
```

Crea `PanelFinanciero` si no existe, ejecuta `sql\001_esquema.sql` y `sql\002_datos_prueba.sql`, y verifica los conteos. El script de datos es idempotente: se puede ejecutar varias veces y regenera la información con fechas relativas a hoy.

Si PowerShell bloquea scripts:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\crear-bd.ps1
```

> La base se llama `PanelFinanciero` y es independiente de cualquier base existente en el equipo.

#### Alternativa: LocalDB

SQL Server LocalDB es una instancia embebida para desarrollo, sin servicio ni configuración adicional. Se instala con Visual Studio (componente *SQL Server Express LocalDB*) o con `SqlLocalDB.msi`.

```powershell
.\scripts\crear-bd.ps1 -Servidor "(localdb)\MSSQLLocalDB"
```

Luego apunta la API a esa instancia:

```powershell
cd api\Panel.Api
$env:ConnectionStrings__Panel = "Server=(localdb)\MSSQLLocalDB;Database=PanelFinanciero;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False"
dotnet run
```

#### Alternativa: Docker

```powershell
docker compose up -d
```

Levanta SQL Server 2022 y ejecuta el esquema y los datos en un contenedor de inicialización. La API se conecta con:

```powershell
$env:ConnectionStrings__Panel = "Server=localhost,1433;Database=PanelFinanciero;User Id=sa;Password=Panel*2026!;TrustServerCertificate=True;Encrypt=False"
dotnet run
```

Los datos persisten en el volumen `sql-data`. Para regenerarlos: `docker compose up -d --force-recreate init-db`. Para eliminar todo: `docker compose down -v`.

### 2. API

Con Visual Studio: abrir `PanelFinanciero.sln` y presionar `F5`.

O por terminal:

```powershell
cd api\Panel.Api
dotnet run
```

- API: <http://localhost:5080>
- Swagger: <http://localhost:5080/swagger>
- Health: <http://localhost:5080/api/health>

La cadena de conexión está en `api/Panel.Api/appsettings.json`:

```json
"Panel": "Server=.\\SQLEXPRESS;Database=PanelFinanciero;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False"
```

### 3. Frontend

```powershell
cd web
npm install
npm start
```

Abre <http://localhost:4200>. El proxy `web/proxy.conf.json` redirige `/api` a `http://localhost:5080`.

### 4. Ambos servicios

```powershell
.\scripts\levantar.ps1
```

Abre API y frontend en ventanas separadas, espera el health check y abre el navegador. Para detenerlos: `.\scripts\detener.ps1`.

## Endpoints

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/health` | Estado de la API |
| GET | `/api/dashboard` | KPIs, serie de 7 días, distribución y últimas propuestas |
| GET | `/api/propuestas` | Bandeja paginada (`fechaDesde`, `fechaHasta`, `estado`, `texto`, `pagina`, `tamano`) |
| GET | `/api/propuestas/estados` | Estados disponibles para filtro |
| POST | `/api/propuestas/{id}/resolver` | Aprueba o rechaza una propuesta pendiente |
| GET | `/api/operaciones` | Movimientos paginados (`fechaDesde`, `fechaHasta`, `tipo` C/D, `texto`, `pagina`, `tamano`) con resumen del filtro |

Ejemplo de resolución:

```http
POST /api/propuestas/1/resolver
Content-Type: application/json

{
  "accion": "APROBAR",
  "usuario": "analista.demo",
  "comentario": "Cumple el perfil de riesgo"
}
```

Respuesta `200`:

```json
{
  "idPropuesta": 1,
  "codigoEstado": "APRO",
  "estado": "Aprobada",
  "usuario": "analista.demo",
  "comentario": "Cumple el perfil de riesgo"
}
```

Si la propuesta ya fue resuelta, la API responde `409` con el estado actual y no escribe una segunda auditoría.

### Fechas

La API acepta `yyyy-MM-dd` (formato de `<input type="date">`) y `dd-MM-yyyy` (cómodo para Swagger). El frontend envía siempre `yyyy-MM-dd`. La bandeja inicia con los últimos 30 días; el dashboard muestra los últimos 7.

## Modelo de datos

```mermaid
erDiagram
    CLIENTE ||--o{ CUENTA : tiene
    CUENTA ||--o{ PROPUESTA : recibe
    TIPO_ESTADO ||--o{ PROPUESTA : clasifica
    CUENTA ||--o{ MOVIMIENTO : registra
    PROPUESTA ||--o{ AUDITORIA_PROPUESTA : audita

    CLIENTE {
        int idCliente PK
        varchar rutCliente
        varchar nombreCliente
        varchar segmento
        varchar ejecutivo
        char flgPep
    }
    CUENTA {
        int idCuenta PK
        int idCliente FK
        varchar numeroCuenta
        varchar tipoCuenta
        char moneda
        decimal saldo
        varchar estado
    }
    PROPUESTA {
        int idPropuesta PK
        int idCuenta FK
        int idEstado FK
        varchar tipoProducto
        decimal monto
        int plazoDias
        decimal tasaAnual
        datetime2 fechaSolicitud
        datetime2 fechaResolucion
    }
    MOVIMIENTO {
        bigint idMovimiento PK
        int idCuenta FK
        datetime2 fecha
        char tipo
        decimal monto
    }
    AUDITORIA_PROPUESTA {
        bigint idAuditoria PK
        int idPropuesta FK
        varchar accion
        varchar estadoAnterior
        varchar estadoNuevo
        varchar usuario
        datetime2 fecha
    }
```

Decisiones de modelo:

- El saldo de la cuenta es un **snapshot**; no se recalcula desde los movimientos. En un sistema productivo se derivaría del libro mayor o de procesos de consolidación.
- Los montos se almacenan en la moneda de la cuenta. Los totales usan `montoClp` con un tipo de cambio fijo de demo (1 USD = 950 CLP); en producción correspondería una tabla histórica de tipos de cambio.
- La auditoría se escribe en la misma transacción que el cambio de estado: si falla el insert, la resolución no se confirma.

## Pruebas y CI

```powershell
# API
cd api\Panel.Api
dotnet build

# Frontend
cd web
npm run build
npm test -- --watch=false
```

El workflow [`.github/workflows/ci.yml`](.github/workflows/ci.yml) compila la API y ejecuta build y pruebas del frontend en cada push y pull request.

Verificación funcional rápida:

1. `GET /api/dashboard` en Swagger.
2. `GET /api/operaciones?tipo=D&pagina=1&tamano=10`.
3. Resolver una propuesta pendiente y revisar la auditoría:

```sql
USE PanelFinanciero;
SELECT TOP (5) *
FROM dbo.AuditoriaPropuesta
ORDER BY idAuditoria DESC;
```

## Roadmap

1. **Autenticación y roles**: JWT, usuario real en auditoría, perfiles analista/supervisor.
2. **Operaciones**: exportación CSV, detalle por cuenta y filtro por segmento.
3. **Máquina de estados**: restringir transiciones y cubrir concurrencia con pruebas de integración.
4. **Pruebas de API**: xUnit con base de datos de prueba.
5. **Observabilidad**: logs estructurados, correlation id y métricas.

## Datos

Todos los clientes, RUT, cuentas y montos son ficticios y se generan mediante scripts. El repositorio no contiene información de clientes reales ni código de terceros.
