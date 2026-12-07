/* ============================================================================
   Torpedo VB.NET - Esquema base
   ----------------------------------------------------------------------------
   Base de datos de practica, 100% ficticia, para ensayar una prueba tecnica
   de VB.NET + WinForms + SQL Server.

   Ejecutar:
     sqlcmd -S .\SQLEXPRESS -E -b -f 65001 -i vbnet-torpedo\sql\001_esquema.sql
     sqlcmd -S .\SQLEXPRESS -E -b -f 65001 -i vbnet-torpedo\sql\002_datos_prueba.sql
     sqlcmd -S .\SQLEXPRESS -E -b -f 65001 -i vbnet-torpedo\sql\003_procedimientos.sql

   O simplemente:
     .\vbnet-torpedo\sql\crear-bd.ps1
   ============================================================================ */

IF DB_ID(N'TorpedoVB') IS NULL
BEGIN
    CREATE DATABASE TorpedoVB;
END;
GO

USE TorpedoVB;
GO

/* ----------------------------------------------------------------------------
   Se recrean las tablas en cada ejecucion.
   Es una base de practica: no hay datos que perder.
   ---------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Cliente', N'U') IS NOT NULL DROP TABLE dbo.Cliente;
IF OBJECT_ID(N'dbo.Estado', N'U') IS NOT NULL DROP TABLE dbo.Estado;
GO

/* ----------------------------------------------------------------------------
   Estado: catalogo que llena el ComboBox
   ---------------------------------------------------------------------------- */
CREATE TABLE dbo.Estado
(
    IdEstado    INT         NOT NULL,
    Codigo      VARCHAR(3)  NOT NULL,
    Descripcion VARCHAR(50) NOT NULL,
    CONSTRAINT PK_Estado PRIMARY KEY (IdEstado),
    CONSTRAINT UQ_Estado_Codigo UNIQUE (Codigo)
);
GO

/* ----------------------------------------------------------------------------
   Cliente: tabla principal del CRUD
   ---------------------------------------------------------------------------- */
CREATE TABLE dbo.Cliente
(
    IdCliente    INT            IDENTITY(1, 1) NOT NULL,
    Rut          VARCHAR(12)    NOT NULL,
    Nombre       VARCHAR(100)   NOT NULL,
    Email        VARCHAR(100)   NULL,
    Telefono     VARCHAR(30)    NULL,
    IdEstado     INT            NOT NULL,
    FechaIngreso DATE           NOT NULL,
    MontoCredito DECIMAL(18, 2) NOT NULL CONSTRAINT DF_Cliente_Monto DEFAULT (0),
    Activo       BIT            NOT NULL CONSTRAINT DF_Cliente_Activo DEFAULT (1),
    CONSTRAINT PK_Cliente PRIMARY KEY (IdCliente),
    CONSTRAINT UQ_Cliente_Rut UNIQUE (Rut),
    CONSTRAINT FK_Cliente_Estado FOREIGN KEY (IdEstado) REFERENCES dbo.Estado (IdEstado)
);
GO

/* Indice para la busqueda por nombre (LIKE '%texto%' igual hara scan,
   pero sirve para ordenar y para busquedas por prefijo). */
CREATE INDEX IX_Cliente_Nombre ON dbo.Cliente (Nombre);
GO

/* Indice para el filtro por fecha + estado, con columnas incluidas
   para no volver a la tabla al listar. */
CREATE INDEX IX_Cliente_FechaIngreso
    ON dbo.Cliente (FechaIngreso)
    INCLUDE (IdEstado, MontoCredito, Activo);
GO

/* ----------------------------------------------------------------------------
   Vista: concentra el join Cliente + Estado para no repetirlo en cada query.
   La usan el SP de consulta y las consultas de ejemplo.
   ---------------------------------------------------------------------------- */
CREATE OR ALTER VIEW dbo.vwClienteDetalle
AS
SELECT c.IdCliente,
       c.Rut,
       c.Nombre,
       c.Email,
       c.Telefono,
       c.IdEstado,
       e.Codigo      AS CodEstado,
       e.Descripcion AS DescEstado,
       c.FechaIngreso,
       c.MontoCredito,
       c.Activo
FROM dbo.Cliente AS c
INNER JOIN dbo.Estado AS e ON e.IdEstado = c.IdEstado;
GO
