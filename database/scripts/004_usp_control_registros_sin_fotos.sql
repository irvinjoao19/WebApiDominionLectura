-- Fase 1: SP de control — registros con menos de 8 fotos
-- NOTA: reemplazar REGISTRO_LECTURA y fechaRegistro con los nombres reales de la tabla y columna de registros.
IF OBJECT_ID(N'[dbo].[USP_CONTROL_REGISTROS_SIN_FOTOS]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[USP_CONTROL_REGISTROS_SIN_FOTOS];
GO

CREATE PROCEDURE [dbo].[USP_CONTROL_REGISTROS_SIN_FOTOS]
    @operarioId INT  = NULL,
    @fecha      DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.[ID_Registro]    AS registroId,
        r.[ID_Operario]    AS operarioId,
        COUNT(f.[fotoId])  AS cantidadFotos
    FROM [dbo].[REGISTRO_LECTURA] r          -- <-- ajustar al nombre real de la tabla
    LEFT JOIN [dbo].[FotoRegistro] f
        ON f.[registroId] = r.[ID_Registro]
    WHERE
        (@operarioId IS NULL OR r.[ID_Operario] = @operarioId)
        AND (@fecha  IS NULL OR CAST(r.[fechaRegistro] AS DATE) = @fecha)   -- <-- ajustar columna fecha
    GROUP BY r.[ID_Registro], r.[ID_Operario]
    HAVING COUNT(f.[fotoId]) < 8
    ORDER BY r.[ID_Operario], r.[ID_Registro];
END
GO
