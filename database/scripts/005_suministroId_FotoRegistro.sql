-- =============================================================================
-- Script 005: agregar suministroId a FotoRegistro y actualizar SPs
--
-- Por qué: las fotos se suben ANTES de que exista un Registro en el servidor,
-- por lo tanto la tabla solo puede identificarlas por suministroId en ese momento.
-- registroId pasa a ser nullable para poder rellenarlo después si se necesita
-- cruzar con la tabla de Registros.
--
-- IMPORTANTE: ejecutar este script en la DB ANTES de publicar el código de B3.
-- =============================================================================

-- -----------------------------------------------------------------------------
-- 1. Hacer registroId nullable
--    El índice existente bloquea el ALTER COLUMN, se elimina primero.
-- -----------------------------------------------------------------------------
IF EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_FotoRegistro_RegistroId'
      AND object_id = OBJECT_ID(N'[dbo].[FotoRegistro]')
)
    DROP INDEX [IX_FotoRegistro_RegistroId] ON [dbo].[FotoRegistro];

ALTER TABLE [dbo].[FotoRegistro]
    ALTER COLUMN [registroId] INT NULL;

-- -----------------------------------------------------------------------------
-- 2. Agregar columna suministroId (idempotente)
-- -----------------------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[FotoRegistro]')
      AND name = 'suministroId'
)
BEGIN
    ALTER TABLE [dbo].[FotoRegistro]
        ADD [suministroId] INT NOT NULL DEFAULT 0;

    PRINT 'Columna suministroId agregada.';
END
ELSE
    PRINT 'Columna suministroId ya existe.';

-- -----------------------------------------------------------------------------
-- 3. Índice en suministroId (idempotente)
-- -----------------------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_FotoRegistro_SuministroId'
      AND object_id = OBJECT_ID(N'[dbo].[FotoRegistro]')
)
BEGIN
    CREATE INDEX [IX_FotoRegistro_SuministroId]
        ON [dbo].[FotoRegistro] ([suministroId]);

    PRINT 'Índice IX_FotoRegistro_SuministroId creado.';
END

-- -----------------------------------------------------------------------------
-- 4. USP_INSERTAR_FOTO_REGISTRO
--    Recibe suministroId en lugar de registroId.
--    Idempotencia por suministroId + nombreArchivo + sha256.
-- -----------------------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[USP_INSERTAR_FOTO_REGISTRO]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[USP_INSERTAR_FOTO_REGISTRO];
GO

CREATE PROCEDURE [dbo].[USP_INSERTAR_FOTO_REGISTRO]
    @suministroId  INT,
    @operarioId    INT,
    @nombreArchivo NVARCHAR(500),
    @sha256        CHAR(64),
    @tamanoBytes   BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM [dbo].[FotoRegistro]
        WHERE [suministroId]  = @suministroId
          AND [nombreArchivo] = @nombreArchivo
          AND [sha256]        = @sha256
    )
    BEGIN
        INSERT INTO [dbo].[FotoRegistro]
            ([suministroId], [operarioId], [nombreArchivo], [sha256], [tamanoBytes], [fechaRecepcion])
        VALUES
            (@suministroId, @operarioId, @nombreArchivo, @sha256, @tamanoBytes, GETDATE());
    END
END
GO

-- -----------------------------------------------------------------------------
-- 5. USP_FOTOS_RECIBIDAS
--    suministroId obligatorio (validado en el controller antes de llamar al SP).
--    Devuelve solo nombre y hash — lo que necesita la conciliación en la app.
--    operarioId opcional para filtros internos/reportes.
-- -----------------------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[USP_FOTOS_RECIBIDAS]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[USP_FOTOS_RECIBIDAS];
GO

CREATE PROCEDURE [dbo].[USP_FOTOS_RECIBIDAS]
    @suministroId INT,
    @operarioId   INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [nombreArchivo] AS nombre,
        [sha256]        AS hash
    FROM [dbo].[FotoRegistro]
    WHERE [suministroId] = @suministroId
      AND (@operarioId IS NULL OR [operarioId] = @operarioId);
END
GO
