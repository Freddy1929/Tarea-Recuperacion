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

        public SocioActivo(string nombreCompleto, string telefono, string email)
        {
            contador++;
            Id = contador;
            NombreCompleto = nombreCompleto;
            Telefono = telefono;
            Email = email;
            FechaRegistro = DateTime.Now;
            EstaActivo = true;
        }

        
        public static SocioActivo CrearSocioDesdeInput()
        {
            Console.Write("\nIngrese nombre completo: ");
            string nombre = Console.ReadLine()?.Trim();

            Console.Write("Ingrese teléfono: ");
            string telefono = Console.ReadLine()?.Trim();

            Console.Write("Ingrese email: ");
            string email = Console.ReadLine()?.Trim();

            return new SocioActivo(nombre, telefono, email);
        }

        public override string ToString()
        {
            return $"Socio #{Id} | {NombreCompleto} | Tel: {Telefono} | Email: {Email} | " +
                   $"Registro: {FechaRegistro.ToShortDateString()} | Activo: {(EstaActivo ? "Sí" : "No")}";
        }
    }
}