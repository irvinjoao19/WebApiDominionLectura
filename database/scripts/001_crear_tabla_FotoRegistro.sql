-- Fase 1: tabla de registro de fotos recibidas
IF NOT EXISTS (
    SELECT 1 FROM sys.objects
    WHERE object_id = OBJECT_ID(N'[dbo].[FotoRegistro]') AND type = 'U'
)
BEGIN
    CREATE TABLE [dbo].[FotoRegistro] (
        [fotoId]         INT            IDENTITY(1,1) NOT NULL,
        [registroId]     INT            NOT NULL,
        [operarioId]     INT            NOT NULL,
        [nombreArchivo]  NVARCHAR(500)  NOT NULL,
        [sha256]         CHAR(64)       NOT NULL,
        [tamanoBytes]    BIGINT         NOT NULL,
        [fechaRecepcion] DATETIME2      NOT NULL CONSTRAINT DF_FotoRegistro_Fecha DEFAULT GETDATE(),
        CONSTRAINT [PK_FotoRegistro] PRIMARY KEY CLUSTERED ([fotoId] ASC)
    );

    CREATE INDEX [IX_FotoRegistro_RegistroId]
        ON [dbo].[FotoRegistro] ([registroId]);

    CREATE INDEX [IX_FotoRegistro_OperarioId_Fecha]
        ON [dbo].[FotoRegistro] ([operarioId], [fechaRecepcion]);

    CREATE INDEX [IX_FotoRegistro_Sha256]
        ON [dbo].[FotoRegistro] ([sha256]);

    PRINT 'Tabla FotoRegistro creada.';
END
ELSE
    PRINT 'Tabla FotoRegistro ya existe.';
