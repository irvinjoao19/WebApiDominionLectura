-- Fase 1: SP para registrar una foto recibida (idempotente)
IF OBJECT_ID(N'[dbo].[USP_INSERTAR_FOTO_REGISTRO]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[USP_INSERTAR_FOTO_REGISTRO];
GO

CREATE PROCEDURE [dbo].[USP_INSERTAR_FOTO_REGISTRO]
    @registroId    INT,
    @operarioId    INT,
    @nombreArchivo NVARCHAR(500),
    @sha256        CHAR(64),
    @tamanoBytes   BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    -- Idempotente: si ya existe la misma foto para el mismo registro, no duplicar
    IF NOT EXISTS (
        SELECT 1 FROM [dbo].[FotoRegistro]
        WHERE [registroId] = @registroId AND [sha256] = @sha256
    )
    BEGIN
        INSERT INTO [dbo].[FotoRegistro]
            ([registroId], [operarioId], [nombreArchivo], [sha256], [tamanoBytes], [fechaRecepcion])
        VALUES
            (@registroId, @operarioId, @nombreArchivo, @sha256, @tamanoBytes, GETDATE());
    END

    -- Devuelve el registro (nuevo o existente)
    SELECT [fotoId], [registroId], [operarioId], [nombreArchivo], [sha256], [tamanoBytes], [fechaRecepcion]
    FROM [dbo].[FotoRegistro]
    WHERE [registroId] = @registroId AND [sha256] = @sha256;
END
GO
