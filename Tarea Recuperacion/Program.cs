using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Tarea_Recuperacion.BaseDeDatos;
using Tarea_Recuperacion.Clase;
using static Tarea_Recuperacion.Persistencia;

namespace Tarea_Recuperacion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            DatosSistema datos = CargarDatos();
            var socios = datos.Socios;
            var pagos = datos.Pagos;
            var empleados = datos.Empleados;
            var reservas = datos.Reservas;

            
            List<Localidad> localidades = new List<Localidad>
            {
                new Localidad(1, "General Av Quito",     DateTime.Now.AddYears(-2), true),
                new Localidad(2, "General Pio Montufar", DateTime.Now.AddYears(-2), true),
                new Localidad(3, "Tribuna General Gomez",DateTime.Now.AddYears(-2), true),
                new Localidad(4, "Tribuna San Martin",   DateTime.Now.AddYears(-2), true),
                new Localidad(5, "Palco Pio Montufar",   DateTime.Now.AddYears(-2), true),
                new Localidad(6, "Suites",               DateTime.Now.AddYears(-2), true)
            };

            
            List<Actividad> actividades = new List<Actividad>
            {
                new Actividad { Nombre = "Tour por el estadio",    DescuentoEntrada = 10, EntradaGratisEstadio = true,  AccesoMuseo = false },
                new Actividad { Nombre = "Acceso completo",         DescuentoEntrada = 25, EntradaGratisEstadio = true,  AccesoMuseo = true  },
                new Actividad { Nombre = "Visita guiada al museo", DescuentoEntrada = 5,  EntradaGratisEstadio = false, AccesoMuseo = true  }
            };

            bool activo = true;
            while (activo)
            {
               
                Console.WriteLine("╔════════════════════════════════════════╗");
                Console.WriteLine("║              MENÚ PRINCIPAL            ║");
                Console.WriteLine("╠════════════════════════════════════════╣");
                Console.WriteLine($"║ {"1. Registrar Socio Activo".PadRight(36)}   ║");
                Console.WriteLine($"║ {"2. Ver Socios Registrados".PadRight(36)}   ║");
                Console.WriteLine($"║ {"3. Ver Localidades Disponibles".PadRight(36)}   ║");
                Console.WriteLine($"║ {"4. Registrar Pago Independiente".PadRight(36)}   ║");
                Console.WriteLine($"║ {"5. Listar Pagos".PadRight(36)}   ║");
                Console.WriteLine($"║ {"6. Registrar Empleado".PadRight(36)}   ║");
                Console.WriteLine($"║ {"7. Ver Empleados".PadRight(36)}   ║");
                Console.WriteLine($"║ {"8. Reservar Entrada al Partido".PadRight(36)}   ║");
                Console.WriteLine($"║ {"9. Ver Reservas".PadRight(36)}   ║");
                Console.WriteLine($"║ {"10. Guardar datos".PadRight(36)}   ║");
                Console.WriteLine($"║ {"11. Cargar datos".PadRight(36)}   ║");
                Console.WriteLine($"║ {"0. Salir".PadRight(36)}   ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        SocioActivo nuevoSocio = SocioActivo.CrearSocioDesdeInput();
                        socios.Add(nuevoSocio);
                        Console.WriteLine("✓ Socio registrado correctamente.");
                        break;

                    case "2":
                        Console.WriteLine("--- Lista de Socios Registrados ---");
                        if (socios.Count == 0)
                            Console.WriteLine("No hay socios registrados.");
                        else
                            socios.ForEach(s => Console.WriteLine(s));
                        break;

                    case "3":
                        Console.WriteLine("--- Localidades Disponibles ---");
                        localidades.ForEach(loc => Console.WriteLine(loc));
                        break;

                    case "4":
                        Console.WriteLine("Actividades futbolísticas disponibles:");
                        actividades.ForEach(a => Console.WriteLine($"- {a.Nombre} ({a.DescuentoEntrada}% dto.)"));

                        Console.WriteLine("\nSeleccione una localidad:");
                        var locPago = SeleccionarLocalidad(localidades);

                        Console.WriteLine("Seleccione una actividad:");
                        var actPago = SeleccionarActividad(actividades);

                        if (locPago != null && actPago != null)
                        {
                            Pago pago = Pago.CrearPagoDesdeInput();
                            pago.Localidad = locPago;
                            pago.Actividad = actPago;
                            pagos.Add(pago);

                            Console.WriteLine($"\n✓ Pago registrado: {locPago.Nombre} + {actPago.Nombre} (dto. {actPago.DescuentoEntrada}%)");
                        }
                        else
                        {
                            Console.WriteLine("No se completó el pago. Datos insuficientes.");
                        }
                        break;

                    case "5":
                        Console.WriteLine("--- Lista de Pagos ---");
                        pagos.ForEach(p => Console.WriteLine(p));
                        break;

                    case "6":
                        Empleado emp = Empleado.CrearEmpleadoDesdeInput();
                        empleados.Add(emp);
                        Console.WriteLine("✓ Empleado registrado correctamente.");
                        break;

                    case "7":
                        Console.WriteLine("--- Lista de Empleados ---");
                        empleados.ForEach(e => Console.WriteLine(e));
                        break;

                    case "8":
                        Reserva res = Reserva.CrearReservaDesdeInput(localidades);
                        reservas.Add(res);
                        pagos.Add(res.PagoReserva);
                        Console.WriteLine("✓ Reserva registrada correctamente.");
                        break;

                    case "9":
                        Console.WriteLine("--- Lista de Reservas ---");
                        reservas.ForEach(r => Console.WriteLine(r));
                        break;

                    case "10":
                        datos.Socios = socios;
                        datos.Pagos = pagos;
                        datos.Empleados = empleados;
                        datos.Reservas = reservas;
                        GuardarDatos(datos);
                        Console.WriteLine("✓ Datos guardados en datos.bin");
                        break;

                    case "11":
                        datos = CargarDatos();
                        socios = datos.Socios;
                        pagos = datos.Pagos;
                        empleados = datos.Empleados;
                        reservas = datos.Reservas;
                        Console.WriteLine("✓ Datos recargados desde datos.bin");
                        break;

                    case "0":
                        activo = false;
                        Console.WriteLine("Cerrando sistema. ¡Hasta pronto!");
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Intenta de nuevo.");
                        break;
                }
            }
        }

        static Localidad SeleccionarLocalidad(List<Localidad> localidades)
        {
            localidades.ForEach(l => Console.WriteLine($"{l.Id}. {l.Nombre}"));
            Console.Write("Ingrese número de localidad: ");
            return int.TryParse(Console.ReadLine(), out int id)
                ? localidades.Find(l => l.Id == id)
                : null;
        }

        static Actividad SeleccionarActividad(List<Actividad> actividades)
        {
            for (int i = 0; i < actividades.Count; i++)
                Console.WriteLine($"{i + 1}. {actividades[i].Nombre}");
            Console.Write("Ingrese número de actividad: ");
            return int.TryParse(Console.ReadLine(), out int sel) && sel >= 1 && sel <= actividades.Count
                ? actividades[sel - 1]
                : null;
        }
    }
}