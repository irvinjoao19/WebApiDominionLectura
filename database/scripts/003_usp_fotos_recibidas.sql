-- Fase 1: SP de conciliación — fotos recibidas por registro u operario+fecha
IF OBJECT_ID(N'[dbo].[USP_FOTOS_RECIBIDAS]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[USP_FOTOS_RECIBIDAS];
GO

CREATE PROCEDURE [dbo].[USP_FOTOS_RECIBIDAS]
    @registroId INT  = NULL,
    @operarioId INT  = NULL,
    @fecha      DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [fotoId],
        [registroId],
        [operarioId],
        [nombreArchivo],
        [sha256],
        [tamanoBytes],
        [fechaRecepcion]
    FROM [dbo].[FotoRegistro]
    WHERE
        (@registroId IS NULL OR [registroId] = @registroId)
        AND (@operarioId IS NULL OR [operarioId] = @operarioId)
        AND (@fecha      IS NULL OR CAST([fechaRecepcion] AS DATE) = @fecha)
    ORDER BY [fechaRecepcion] DESC;
END
GO
