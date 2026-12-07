/* ============================================================================
   Torpedo VB.NET - Procedimientos almacenados
   ----------------------------------------------------------------------------
   Patron que se usa en la app:
     Formulario -> ClsClientes -> ClsConexion -> SP -> DataTable/DataSet

   Notas de seguridad y buenas practicas:
     - Todos los filtros son parametros (@p...). Nunca concatenar texto.
     - SET NOCOUNT ON evita mensajes extra que confunden a ADO.NET.
     - SET XACT_ABORT ON hace rollback automatico ante error grave.
     - THROW devuelve un error entendible y conserva el numero para el catch.
   ============================================================================ */

USE TorpedoVB;
GO

/* ----------------------------------------------------------------------------
   Rcp_Estado_Listar: llena el ComboBox.
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.Rcp_Estado_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdEstado,
           Codigo,
           Descripcion
    FROM dbo.Estado
    ORDER BY IdEstado;
END;
GO

/* ----------------------------------------------------------------------------
   Rcp_Cliente_Consultar: busqueda con filtros opcionales.
   Pasar NULL en un parametro significa "no filtrar por ese campo".
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.Rcp_Cliente_Consultar
    @pIdCliente   INT          = NULL,
    @pTexto       VARCHAR(100) = NULL,
    @pIdEstado    INT          = NULL,
    @pFechaDesde  DATE         = NULL,
    @pFechaHasta  DATE         = NULL,
    @pSoloActivos BIT          = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT v.IdCliente,
           v.Rut,
           v.Nombre,
           v.Email,
           v.Telefono,
           v.IdEstado,
           v.CodEstado,
           v.DescEstado,
           v.FechaIngreso,
           v.MontoCredito,
           v.Activo
    FROM dbo.vwClienteDetalle AS v
    WHERE (@pIdCliente IS NULL OR v.IdCliente = @pIdCliente)
      AND (@pIdEstado IS NULL OR v.IdEstado = @pIdEstado)
      AND (@pFechaDesde IS NULL OR v.FechaIngreso >= @pFechaDesde)
      AND (@pFechaHasta IS NULL OR v.FechaIngreso <= @pFechaHasta)
      AND (@pSoloActivos = 0 OR v.Activo = 1)
      AND (@pTexto IS NULL
           OR v.Rut LIKE '%' + @pTexto + '%'
           OR v.Nombre LIKE '%' + @pTexto + '%')
    ORDER BY v.IdCliente;
END;
GO

/* ----------------------------------------------------------------------------
   Rcp_Cliente_Guardar: sirve para insertar y actualizar.
   Si @pIdCliente = 0 inserta y devuelve el ID nuevo en un SELECT.
   Si @pIdCliente > 0 actualiza; si la fila no existe, lanza error 50001.
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.Rcp_Cliente_Guardar
    @pIdCliente    INT           = 0,
    @pRut          VARCHAR(12),
    @pNombre       VARCHAR(100),
    @pEmail        VARCHAR(100)  = NULL,
    @pTelefono     VARCHAR(30)   = NULL,
    @pIdEstado     INT,
    @pFechaIngreso DATE,
    @pMontoCredito DECIMAL(18, 2) = 0,
    @pActivo       BIT           = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /* Validaciones del servidor: nunca confiar solo en el formulario. */
    IF @pRut IS NULL OR LTRIM(RTRIM(@pRut)) = ''
        THROW 50002, 'El RUT es obligatorio.', 1;

    IF @pNombre IS NULL OR LTRIM(RTRIM(@pNombre)) = ''
        THROW 50002, 'El nombre es obligatorio.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Estado WHERE IdEstado = @pIdEstado)
        THROW 50003, 'El estado indicado no existe.', 1;

    IF @pFechaIngreso IS NULL
        THROW 50002, 'La fecha de ingreso es obligatoria.', 1;

    IF @pMontoCredito < 0
        THROW 50002, 'El monto no puede ser negativo.', 1;

    BEGIN TRY
        IF @pIdCliente = 0
        BEGIN
            INSERT INTO dbo.Cliente
                (Rut, Nombre, Email, Telefono, IdEstado, FechaIngreso, MontoCredito, Activo)
            VALUES
                (LTRIM(RTRIM(@pRut)),
                 LTRIM(RTRIM(@pNombre)),
                 NULLIF(LTRIM(RTRIM(@pEmail)), ''),
                 NULLIF(LTRIM(RTRIM(@pTelefono)), ''),
                 @pIdEstado,
                 @pFechaIngreso,
                 @pMontoCredito,
                 @pActivo);

            SET @pIdCliente = CAST(SCOPE_IDENTITY() AS INT);
        END
        ELSE
        BEGIN
            UPDATE dbo.Cliente
               SET Rut          = LTRIM(RTRIM(@pRut)),
                   Nombre       = LTRIM(RTRIM(@pNombre)),
                   Email        = NULLIF(LTRIM(RTRIM(@pEmail)), ''),
                   Telefono     = NULLIF(LTRIM(RTRIM(@pTelefono)), ''),
                   IdEstado     = @pIdEstado,
                   FechaIngreso = @pFechaIngreso,
                   MontoCredito = @pMontoCredito,
                   Activo       = @pActivo
             WHERE IdCliente = @pIdCliente;

            IF @@ROWCOUNT = 0
                THROW 50001, 'El cliente ya no existe. Vuelva a buscar.', 1;
        END

        SELECT @pIdCliente AS IdCliente;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

/* ----------------------------------------------------------------------------
   Rcp_Cliente_Eliminar: devuelve las filas afectadas por OUTPUT.
   Con SET NOCOUNT ON, ExecuteNonQuery devuelve -1, por eso el OUTPUT.
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.Rcp_Cliente_Eliminar
    @pIdCliente      INT,
    @pFilasAfectadas INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DELETE FROM dbo.Cliente
     WHERE IdCliente = @pIdCliente;

    SET @pFilasAfectadas = @@ROWCOUNT;
END;
GO

/* ----------------------------------------------------------------------------
   Extra para la prueba: listado paginado.
   OFFSET/FETCH es la forma moderna de paginar en SQL Server 2012+.
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.Rcp_Cliente_ListarPaginado
    @pPagina INT = 1,
    @pTamano INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    IF @pPagina < 1 SET @pPagina = 1;
    IF @pTamano < 1 SET @pTamano = 10;
    IF @pTamano > 100 SET @pTamano = 100;

    SELECT COUNT(*) AS Total
    FROM dbo.Cliente;

    SELECT v.IdCliente,
           v.Rut,
           v.Nombre,
           v.Email,
           v.Telefono,
           v.IdEstado,
           v.DescEstado,
           v.FechaIngreso,
           v.MontoCredito,
           v.Activo
    FROM dbo.vwClienteDetalle AS v
    ORDER BY v.IdCliente
    OFFSET (@pPagina - 1) * @pTamano ROWS
    FETCH NEXT @pTamano ROWS ONLY;
END;
GO
