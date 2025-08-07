using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Recuperacion.Clase
{
    [Serializable]
    public class Reserva
    {

        public int Id { get; set; }
        public string CedulaSocio { get; set; }
        public Localidad LocalidadReservada { get; set; }
        public DateTime FechaReserva { get; set; }
        public Pago PagoReserva { get; set; }


        public string NombreSocio { get; set; }
        public string EmailSocio { get; set; }
        public string TelefonoSocio { get; set; }
        public bool EsVIP { get; set; }
        public string TipoEvento { get; set; }
        public string EstadoReserva { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Observaciones { get; set; }
        public string MetodoPago { get; set; }
        public string CodigoConfirmacion { get; set; }
        public string UbicacionAsiento { get; set; }
        public int CantidadEntradas { get; set; }

        public Reserva(int id, string cedulaSocio, Localidad localidad, DateTime fechaReserva, Pago pago)
        {
            Id = id;
            CedulaSocio = cedulaSocio;
            LocalidadReservada = localidad;
            FechaReserva = fechaReserva;
            PagoReserva = pago;


            FechaCreacion = DateTime.Now;
            EstadoReserva = "Pendiente";
            MetodoPago = pago?.Metodo ?? "No especificado";
            CodigoConfirmacion = Guid.NewGuid().ToString().Substring(0, 8);
            CantidadEntradas = 1;
        }

        public override string ToString()
        {
            string estadoPago = PagoReserva != null ? "Pagada" : "Pendiente";
            return $"️ Reserva #{Id} - Socio: {CedulaSocio}, Localidad: {LocalidadReservada?.Nombre}, Fecha: {FechaReserva.ToShortDateString()}, Estado: {estadoPago}";
        }

        public static Reserva CrearReservaDesdeInput(List<Localidad> localidades)
        {
            Console.WriteLine("Ingrese la cédula del socio:");
            string cedula = Console.ReadLine();

            Console.WriteLine("Seleccione la localidad:");
            Localidad localidadSeleccionada = SeleccionarLocalidad(localidades);

            Console.WriteLine("Ingrese la fecha del partido (formato yyyy-MM-dd):");
            DateTime fecha;
            while (!DateTime.TryParse(Console.ReadLine(), out fecha))
            {
                Console.WriteLine(" Fecha inválida. Intente nuevamente:");
            }

            Console.WriteLine("Realizando pago de la entrada:");
            Pago pagoReserva = Pago.CrearPagoDesdeInput();
            pagoReserva.Localidad = localidadSeleccionada;

            int nuevoId = new Random().Next(1000, 9999);
            var reserva = new Reserva(nuevoId, cedula, localidadSeleccionada, fecha, pagoReserva);



            return reserva;
        }

        private static Localidad SeleccionarLocalidad(List<Localidad> localidades)
        {
            foreach (var loc in localidades)
                Console.WriteLine($"{loc.Id}. {loc.Nombre}");

            Console.Write("Ingrese el número de localidad: ");
            if (int.TryParse(Console.ReadLine(), out int id))
                return localidades.Find(l => l.Id == id);

            Console.WriteLine(" Entrada inválida.");
            return null;
        }
    }
}