using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Recuperacion.Clase;

namespace Tarea_Recuperacion.BaseDeDatos
{
    [Serializable]
    public class DatosSistema
    {
        public List<SocioActivo> Socios { get; set; }
        public List<Pago> Pagos { get; set; }
        public List<Empleado> Empleados { get; set; }
        public List<Reserva> Reservas { get; set; }

        public DatosSistema()
        {
            Socios = new List<SocioActivo>();
            Pagos = new List<Pago>();
            Empleados = new List<Empleado>();
            Reservas = new List<Reserva>();
        }
    }
}
