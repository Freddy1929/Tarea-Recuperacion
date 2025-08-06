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

        public Localidad(int id, string nombre, DateTime fechaCreacion, bool activa)
        {
            Id = id;
            Nombre = nombre;
            FechaCreacion = fechaCreacion;
            Activa = activa;
        }


        public override string ToString()
        {
            return $"{Id}. {Nombre} | Creada: {FechaCreacion.ToShortDateString()} | Estado: {(Activa ? "Activa" : "Inactiva")}";
        }
    }
}


