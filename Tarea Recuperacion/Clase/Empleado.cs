using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Recuperacion.Clase
{
    [Serializable]
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Cargo { get; set; }
        public DateTime FechaIngreso { get; set; }

        public Empleado(int id, string nombre, string cargo, DateTime fechaIngreso)
        {
            Id = id;
            Nombre = nombre;
            Cargo = cargo;
            FechaIngreso = fechaIngreso;
        }

        public override string ToString()
        {
            return $"Empleado #{Id} | Nombre: {Nombre} | Cargo: {Cargo} | Ingreso: {FechaIngreso.ToShortDateString()}";
        }

        public static Empleado CrearEmpleadoDesdeInput()
        {
            Console.Write("Ingrese el ID del empleado: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el nombre del empleado: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese el cargo del empleado: ");
            string cargo = Console.ReadLine();

            Console.Write("Ingrese la fecha de ingreso (formato YYYY-MM-DD): ");
            DateTime fecha = DateTime.Parse(Console.ReadLine());

            return new Empleado(id, nombre, cargo, fecha);
        }
    }
}