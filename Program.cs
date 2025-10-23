using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libreriacitasMCR;

namespace gestionandocitasMCR
{
    class Program
    {
        static void Main(string[] args)
        {
            // Mensaje inicial de la evaluación
            Console.WriteLine("EVALUACIÓN T2");
            Console.WriteLine("MENDOZA COTRINA RODRIGO – " + DateTime.Now.AddHours(0));

            // Instancia del gestor de citas para usar los métodos de la librería
            GestorCitas gestor = new GestorCitas();
            int opcion;

            do
            {
                // Menú de opciones
                Console.WriteLine("--- MENÚ DE CITAS ---");
                Console.WriteLine("1. Agregar Cita");
                Console.WriteLine("2. Eliminar Cita");
                Console.WriteLine("3. Ver Cita Agendada");
                Console.WriteLine("4. Salir");
                Console.Write("Elija una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        // Opción para agregar cita
                        Console.Write("Nombre del cliente: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Servicio: ");
                        string servicio = Console.ReadLine();
                        Console.Write("Fecha (yyyy-MM-dd HH:mm): ");
                        DateTime fecha = DateTime.Parse(Console.ReadLine());

                        gestor.AgregarCita(nombre, servicio, fecha);
                        Console.WriteLine(" Cita agregada correctamente.");
                        break;

                    case 2:
                        // Opción para eliminar la cita
                        gestor.EliminarCita();
                        Console.WriteLine(" Cita eliminada correctamente.");
                        break;

                    case 3:
                        // Opción para mostrar la cita agendada
                        Console.WriteLine(" Cita Agendada:");
                        Console.WriteLine(gestor.VerCita());
                        break;

                    case 4:
                        // Opción para salir del programa
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }

            } while (opcion != 4); // se repetira el ciclo hasta que se elija la opcion 4(salir)
        }
    }
}
