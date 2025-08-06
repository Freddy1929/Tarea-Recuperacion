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

        public Pago(int id, DateTime fechaPago, double monto)
        {
            Id = id;
            FechaPago = fechaPago;
            Monto = monto;
        }

        public override string ToString()
        {
            string localidadStr = Localidad != null ? Localidad.Nombre : "Sin localidad";
            string actividadStr = Actividad != null ? $"{Actividad.Nombre} ({Actividad.DescuentoEntrada}%)" : "Sin actividad";

            return $"Pago #{Id} | Fecha: {FechaPago.ToShortDateString()} | Monto: ${Monto} | " +
                   $"Localidad: {localidadStr} | Actividad: {actividadStr}";
        }

        public static Pago CrearPagoDesdeInput()
        {
            Console.Write("Ingrese el ID del pago: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el monto del pago: ");
            double monto = double.Parse(Console.ReadLine());

            return new Pago(id, DateTime.Now, monto);
        }
    }
}