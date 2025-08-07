using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Recuperacion.Clase
{
    [Serializable]
    public class SocioActivo
    {
        private static int contador = 0;


        public int Id { get; private set; }
        public string NombreCompleto { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public DateTime FechaRegistro { get; private set; }
        public bool EstaActivo { get; set; }

        public string Cedula { get; set; }
        public string Direccion { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Nacionalidad { get; set; }
        public string Genero { get; set; }
        public string EstadoCivil { get; set; }
        public string Ocupacion { get; set; }
        public string NivelEducativo { get; set; }
        public bool TieneBeneficios { get; set; }
        public string TipoSocio { get; set; }
        public string CodigoSocio { get; set; }
        public string Observaciones { get; set; }

        public SocioActivo(string nombreCompleto, string telefono, string email)
        {
            contador++;
            Id = contador;
            NombreCompleto = nombreCompleto;
            Telefono = telefono;
            Email = email;
            FechaRegistro = DateTime.Now;
            EstaActivo = true;

            Cedula = "0000000000";
            Direccion = "Sin dirección";
            FechaNacimiento = DateTime.Now.AddYears(-30);
            Nacionalidad = "Ecuatoriana";
            Genero = "No especificado";
            EstadoCivil = "Soltero";
            Ocupacion = "Sin ocupación";
            NivelEducativo = "No especificado";
            TieneBeneficios = false;
            TipoSocio = "Regular";
            CodigoSocio = Guid.NewGuid().ToString().Substring(0, 6);
            Observaciones = "Ninguna";
        }

        public static SocioActivo CrearSocioDesdeInput()
        {
            Console.Write("\nNombre completo: ");
            string nombre = Console.ReadLine()?.Trim();

            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine()?.Trim();

            Console.Write("Email: ");
            string email = Console.ReadLine()?.Trim();

            Console.Write("Cédula: ");
            string cedula = Console.ReadLine()?.Trim();

            Console.Write("Dirección: ");
            string direccion = Console.ReadLine()?.Trim();

            Console.Write("Fecha de nacimiento (YYYY-MM-DD): ");
            DateTime fechaNacimiento = DateTime.Parse(Console.ReadLine());

            Console.Write("Nacionalidad: ");
            string nacionalidad = Console.ReadLine()?.Trim();

            Console.Write("Género: ");
            string genero = Console.ReadLine()?.Trim();

            Console.Write("Estado civil: ");
            string estadoCivil = Console.ReadLine()?.Trim();

            Console.Write("Ocupación: ");
            string ocupacion = Console.ReadLine()?.Trim();

            Console.Write("Nivel educativo: ");
            string nivelEducativo = Console.ReadLine()?.Trim();

            Console.Write("¿Tiene beneficios? (true/false): ");
            bool beneficios = bool.Parse(Console.ReadLine());

            Console.Write("Tipo de socio: ");
            string tipoSocio = Console.ReadLine()?.Trim();

            Console.Write("Observaciones: ");
            string observaciones = Console.ReadLine()?.Trim();

            var socio = new SocioActivo(nombre, telefono, email)
            {
                Cedula = cedula,
                Direccion = direccion,
                FechaNacimiento = fechaNacimiento,
                Nacionalidad = nacionalidad,
                Genero = genero,
                EstadoCivil = estadoCivil,
                Ocupacion = ocupacion,
                NivelEducativo = nivelEducativo,
                TieneBeneficios = beneficios,
                TipoSocio = tipoSocio,
                Observaciones = observaciones
            };

            return socio;
        }

        public override string ToString()
        {
            return $"Socio #{Id} | {NombreCompleto} | Tel: {Telefono} | Email: {Email} | " +
                   $"Registro: {FechaRegistro.ToShortDateString()} | Activo: {(EstaActivo ? "Sí" : "No")}";
        }
    }
   
}