using System;

namespace Entidades
{
    public class FotoRegistro
    {
        public int      fotoId        { get; set; }
        public int      suministroId  { get; set; }  // identificador del suministro al momento del envío
        public int      registroId    { get; set; }  // nullable en DB — se rellena al cruzar con Registro
        public int      operarioId    { get; set; }
        public string   nombreArchivo { get; set; }
        public string   sha256        { get; set; }
        public long     tamanoBytes   { get; set; }
        public DateTime fechaRecepcion { get; set; }
    }

    public class FotoRecibida
    {
        public string nombre { get; set; }
        public string hash   { get; set; }
    }

    public class FotoRegistroRespuesta
    {
        public bool   ok     { get; set; }
        public string nombre { get; set; }
        public string hash   { get; set; }
        public string codigo { get; set; }
        public string mensaje { get; set; }
    }
}
