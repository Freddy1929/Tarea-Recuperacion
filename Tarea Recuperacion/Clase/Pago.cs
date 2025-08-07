using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Recuperacion.Clase
{
    [Serializable]
    public class Pago
    {

        public int Id { get; set; }
        public DateTime FechaPago { get; set; }
        public double Monto { get; set; }
        public Localidad Localidad { get; set; }
        public Actividad Actividad { get; set; }


        public string Metodo { get; set; }
        public string Estado { get; set; }
        public string Moneda { get; set; }
        public string NombrePagador { get; set; }
        public string CedulaPagador { get; set; }
        public string EmailPagador { get; set; }
        public string TelefonoPagador { get; set; }
        public string CodigoTransaccion { get; set; }
        public bool EsReembolsable { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Observaciones { get; set; }
        public string PlataformaPago { get; set; }

        public Pago(int id, DateTime fechaPago, double monto)
        {
            Id = id;
            FechaPago = fechaPago;
            Monto = monto;


            Metodo = "Efectivo";
            Estado = "Pendiente";
            Moneda = "USD";
            FechaRegistro = DateTime.Now;
            CodigoTransaccion = Guid.NewGuid().ToString().Substring(0, 10);
            EsReembolsable = false;
            PlataformaPago = "Caja";
        }

        public override string ToString()
        {
            string localidadStr = Localidad != null ? Localidad.Nombre : "Sin localidad";
            string actividadStr = Actividad != null ? $"{Actividad.Nombre} ({Actividad.DescuentoEntrada}%)" : "Sin actividad";

            return $"Pago #{Id} | Fecha: {FechaPago.ToShortDateString()} | Monto: ${Monto} {Moneda} | " +
                   $"Método: {Metodo} | Estado: {Estado} | Localidad: {localidadStr} | Actividad: {actividadStr}";
        }

        public static Pago CrearPagoDesdeInput()
        {
            Console.Write("Ingrese el ID del pago: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el monto del pago: ");
            double monto = double.Parse(Console.ReadLine());

            var pago = new Pago(id, DateTime.Now, monto);


            return pago;
        }
    }
}