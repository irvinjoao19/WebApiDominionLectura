using System;

namespace Entidades
{
    public class FotoValidacionException : Exception
    {
        public string Codigo { get; }

        public FotoValidacionException(string codigo, string mensaje) : base(mensaje)
        {
            Codigo = codigo;
        }
    }
}
