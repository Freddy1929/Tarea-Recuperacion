using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Tarea_Recuperacion.Clase
{
    [Serializable]
    public class Empleado
    {

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Cargo { get; set; }
        public DateTime FechaIngreso { get; set; }

        public string Cedula { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public double Salario { get; set; }
        public bool Activo { get; set; }
        public string Departamento { get; set; }
        public string Direccion { get; set; }
        public string NivelEducativo { get; set; }
        public string EstadoCivil { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Nacionalidad { get; set; }
        public string Supervisor { get; set; }

        public Empleado(int id, string nombre, string cargo, DateTime fechaIngreso)
        {
            Id = id;
            Nombre = nombre;
            Cargo = cargo;
            FechaIngreso = fechaIngreso;

            Activo = true;
            Salario = 500.00;
            Departamento = "Administración";
            Nacionalidad = "Ecuatoriana";
            Supervisor = "Sin asignar";
            FechaNacimiento = DateTime.Now.AddYears(-30);
            EstadoCivil = "Soltero";
            NivelEducativo = "Universitario";
            Direccion = "Sin dirección";
            Email = "sin@email.com";
            Telefono = "0000000000";
            Cedula = "0000000000";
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

            var empleado = new Empleado(id, nombre, cargo, fecha);



            return empleado;
        }
    }
}