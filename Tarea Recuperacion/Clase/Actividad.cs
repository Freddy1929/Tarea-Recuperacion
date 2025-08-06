using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Recuperacion.Clase
{
    [Serializable]
    public class Actividad
    {
        public string Nombre { get; set; }
        public int DescuentoEntrada { get; set; }
        public bool EntradaGratisEstadio { get; set; }
        public bool AccesoMuseo { get; set; }

        public override string ToString()
        {
            return $"{Nombre} | Descuento: {DescuentoEntrada}% | Estadio gratis: {(EntradaGratisEstadio ? "Sí" : "No")} | Museo: {(AccesoMuseo ? "Sí" : "No")}";
        }
    }
}