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

        public Reserva(int id, string cedulaSocio, Localidad localidad, DateTime fechaReserva, Pago pago)
        {
            Id = id;
            CedulaSocio = cedulaSocio;
            LocalidadReservada = localidad;
            FechaReserva = fechaReserva;
            PagoReserva = pago;
        }

        public override string ToString()
        {
            string estadoPago = PagoReserva != null ? "Pagada" : "Pendiente";
            return $"🎟️ Reserva #{Id} - Socio: {CedulaSocio}, Localidad: {LocalidadReservada.Nombre}, Fecha: {FechaReserva.ToShortDateString()}, Estado: {estadoPago}";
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
                Console.WriteLine("⚠ Fecha inválida. Intente nuevamente:");
            }

            Console.WriteLine("Realizando pago de la entrada:");
            Pago pagoReserva = Pago.CrearPagoDesdeInput();
            pagoReserva.Localidad = localidadSeleccionada;

            int nuevoId = new Random().Next(1000, 9999);
            return new Reserva(nuevoId, cedula, localidadSeleccionada, fecha, pagoReserva);
        }

        private static Localidad SeleccionarLocalidad(List<Localidad> localidades)
        {
            foreach (var loc in localidades)
                Console.WriteLine($"{loc.Id}. {loc.Nombre}");

            Console.Write("Ingrese el número de localidad: ");
            if (int.TryParse(Console.ReadLine(), out int id))
                return localidades.Find(l => l.Id == id);

            Console.WriteLine("⚠ Entrada inválida.");
            return null;
        }
    }
}



