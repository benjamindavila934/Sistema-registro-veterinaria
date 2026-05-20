using System;

namespace SistemaVeterinaria
{
    internal class Program
    {
        static void Main(string[] args)
            {
                int opcion;

                do
                {
                    Console.Clear();

                    Console.WriteLine("====================================");
                    Console.WriteLine("      VETERINARIA PATITAS SUAVES");
                    Console.WriteLine("====================================");
                    Console.WriteLine("1. Registrar mascota");
                    Console.WriteLine("2. Registrar vacunas");
                    Console.WriteLine("3. Agendar citas");
                    Console.WriteLine("4. Buscar mascota");
                    Console.WriteLine("5. Mostrar registros");
                    Console.WriteLine("6. Editar datos");
                    Console.WriteLine("7. Salir");
                    Console.WriteLine("====================================");
                    Console.Write("Seleccione una opción: ");

                    bool conversion = int.TryParse(Console.ReadLine(), out opcion);

                    if (!conversion)
                    {
                        Console.WriteLine("\nOpción inválida");
                        Console.ReadKey();
                        continue;
                    }

                    switch (opcion)
                    {
                        case 1:
                            RegistroMascotas.RegistrarMascota();
                            break;

                        case 2:
                            Vacunas.RegistrarVacunas();
                            break;

                        case 3:
                            Citas.AgendarCita();
                            break;

                        case 4:
                            Busquedas.BuscarMascota();
                            break;

                        case 5:
                            Reportes.MostrarRegistros();
                            break;

                        case 6:
                            Edicion.EditarDatos();
                            break;

                        case 7:
                            Console.WriteLine("\nGracias por usar el sistema");
                            break;

                        default:
                            Console.WriteLine("\nLa opción no existe");
                            Console.ReadKey();
                            break;
                    }

                } while (opcion != 7);
            }
        }
    }
         