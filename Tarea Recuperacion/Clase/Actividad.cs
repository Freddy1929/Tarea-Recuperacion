using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Tarea_Recuperacion.Clase
{
    [Serializable]
    public class Actividad
    {

        public string Nombre { get; set; }
        public int DescuentoEntrada { get; set; }
        public bool EntradaGratisEstadio { get; set; }
        public bool AccesoMuseo { get; set; }


        public string TipoActividad { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Ubicacion { get; set; }
        public int CapacidadMaxima { get; set; }
        public string Responsable { get; set; }
        public bool RequiereRegistroPrevio { get; set; }
        public string PublicoObjetivo { get; set; }
        public string Categoria { get; set; }
        public string CodigoActividad { get; set; }
        public bool TieneCertificado { get; set; }

        public Actividad()
        {

            TipoActividad = "Cultural";
            Descripcion = "Sin descripción";
            FechaInicio = DateTime.Now;
            FechaFin = DateTime.Now.AddDays(1);
            Ubicacion = "Sala principal";
            CapacidadMaxima = 100;
            Responsable = "Sin asignar";
            RequiereRegistroPrevio = false;
            PublicoObjetivo = "General";
            Categoria = "Educativa";
            CodigoActividad = Guid.NewGuid().ToString().Substring(0, 6);
            TieneCertificado = false;
        }

        public override string ToString()
        {
            return $"{Nombre} | Descuento: {DescuentoEntrada}% | Estadio gratis: {(EntradaGratisEstadio ? "Sí" : "No")} | Museo: {(AccesoMuseo ? "Sí" : "No")}";
        }
    }
}