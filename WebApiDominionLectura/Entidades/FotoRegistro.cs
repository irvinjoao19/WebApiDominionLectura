using System;

namespace Entidades
{
    public class FotoRegistro
    {
        public int fotoId { get; set; }
        public int registroId { get; set; }
        public int operarioId { get; set; }
        public string nombreArchivo { get; set; }
        public string sha256 { get; set; }
        public long tamanoBytes { get; set; }
        public DateTime fechaRecepcion { get; set; }
    }

    public class FotoRegistroRespuesta
    {
        public bool guardado { get; set; }
        public string nombreArchivo { get; set; }
        public string sha256 { get; set; }
        public string mensaje { get; set; }
    }
}
