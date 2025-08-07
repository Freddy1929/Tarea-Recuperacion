using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Recuperacion.Clase
{
    [Serializable]
    public class Localidad
    {

        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool Activa { get; set; }


        public string TipoLocalidad { get; set; }
        public int Capacidad { get; set; }
        public string Ubicacion { get; set; }
        public double PrecioBase { get; set; }
        public bool TieneAccesoDiscapacitados { get; set; }
        public bool TieneEstacionamiento { get; set; }
        public string Responsable { get; set; }
        public string HorarioApertura { get; set; }
        public string HorarioCierre { get; set; }
        public string Descripcion { get; set; }
        public string CodigoInterno { get; set; }
        public string ZonaSeguridad { get; set; }

        public Localidad(int id, string nombre, DateTime fechaCreacion, bool activa)
        {
            Id = id;
            Nombre = nombre;
            FechaCreacion = fechaCreacion;
            Activa = activa;

            TipoLocalidad = "General";
            Capacidad = 100;
            Ubicacion = "Sector A";
            PrecioBase = 10.0;
            TieneAccesoDiscapacitados = false;
            TieneEstacionamiento = false;
            Responsable = "Sin asignar";
            HorarioApertura = "08:00";
            HorarioCierre = "22:00";
            Descripcion = "Localidad estándar";
            CodigoInterno = Guid.NewGuid().ToString().Substring(0, 6);
            ZonaSeguridad = "Media";
        }

        public override string ToString()
        {
            return $"{Id}. {Nombre} | Creada: {FechaCreacion.ToShortDateString()} | Estado: {(Activa ? "Activa" : "Inactiva")}";
        }
    }
}


