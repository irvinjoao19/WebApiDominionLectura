using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Registro
    {
        public int iD_Registro { get; set; } // tambien se utiliza para id_Reparto
        public int iD_Operario { get; set; }
        public int iD_Suministro { get; set; }  // para tipo 6 = medidor
        public int suministro_Numero { get; set; }
        public int iD_TipoLectura { get; set; }
        public string registro_Fecha_SQLITE { get; set; }
        public string registro_Latitud { get; set; }
        public string registro_Longitud { get; set; }
        public string registro_Lectura { get; set; }
        public string registro_Confirmar_Lectura { get; set; }
        public string registro_Observacion { get; set; }
        public string grupo_Incidencia_Codigo { get; set; }
        public string registro_TieneFoto { get; set; }
        public string registro_TipoProceso { get; set; }
        public string fecha_Sincronizacion_Android { get; set; }
        public string registro_Constancia { get; set; } // para tipo 6 = contrato
        public string registro_Desplaza { get; set; }
        public string codigo_Resultado { get; set; }
        public string horaActa { get; set; }
        public string suministroCliente { get; set; }
        public string suministroDireccion { get; set; }
        public int tipo { get; set; }
        public int id_Observacion { get; set; }
        public int lecturaManual { get; set; }
        public int motivoId { get; set; }
        public int parentId { get; set; }
        public string nombre { get; set; }
        public string dni { get; set; }
        public string fechaInicio { get; set; }
        public string fechaFinal { get; set; }
        public List<RegistroPhoto> photos { get; set; }
        public RegistroRecibo recibo { get; set; }
    }

    public class RegistroPhoto
    {
        public int iD_Registro { get; set; }
        public string rutaFoto { get; set; }
        public string fecha_Sincronizacion_Android { get; set; }
        public string latitud { get; set; }
        public string longitud { get; set; }
        public int estado { get; set; }
    }

    public class RegistroRecibo
    {
        public int reciboId { get; set; }
        public int repartoId { get; set; }
        public int operarioId { get; set; }
        public int tipo { get; set; }
        public string ciclo { get; set; }
        public int year { get; set; }
        public int piso { get; set; }
        public int formatoVivienda { get; set; }
        public string otrosVivienda { get; set; }
        public int formatoCargoColor { get; set; }
        public string otrosCargoColor { get; set; }
        public int formatoCargoPuerta { get; set; }
        public string otrosCargoPuerta { get; set; }
        public int formatoCargoColorPuerta { get; set; }
        public string otrosCargoColorPuerta { get; set; }
        public int formatoCargoRecibo { get; set; }
        public string dniCargoRecibo { get; set; }
        public string parentesco { get; set; }
        public int formatoCargoDevuelto { get; set; }
        public string fechaMax { get; set; }
        public string fechaEntrega { get; set; }
        public string observacionCargo { get; set; }
        public string firmaCliente { get; set; }
    }
}
