using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaVeterinaria
{
    internal class Edicion
    {
        public static void EditarDatos()
        {
            Console.Clear();

            Console.WriteLine("===== EDITAR DATOS =====\n");

            // Verificar si hay datos registrados
            if (DatosVeterinaria.contadorMascotas == 0)
            {
                Console.WriteLine("No hay mascotas registradas");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese el nombre de la mascota: ");
            string nombreBuscar = Console.ReadLine();

            bool encontrada = false;

            // Buscar mascota
            for (int i = 0; i < DatosVeterinaria.contadorMascotas; i++)
            {
                if (DatosVeterinaria.nombreMascota[i].ToLower() == nombreBuscar.ToLower())
                {
                    encontrada = true;

                    int opcion;

                    do
                    {
                        Console.Clear();

                        Console.WriteLine("===== EDITAR INFORMACIÓN =====\n");

                        Console.WriteLine("Mascota: " + DatosVeterinaria.nombreMascota[i]);

                        Console.WriteLine("\n1. Editar nombre");
                        Console.WriteLine("2. Editar tipo de animal");
                        Console.WriteLine("3. Editar raza");
                        Console.WriteLine("4. Editar edad");
                        Console.WriteLine("5. Editar peso");
                        Console.WriteLine("6. Editar dueño");
                        Console.WriteLine("7. Editar teléfono");
                        Console.WriteLine("8. Salir");

                        Console.Write("\nSeleccione una opción: ");
                        opcion = int.Parse(Console.ReadLine());

                        switch (opcion)
                        {
                            case 1:

                                Console.Write("Nuevo nombre: ");
                                DatosVeterinaria.nombreMascota[i] = Console.ReadLine();

                                Console.WriteLine("Nombre actualizado correctamente");
                                break;

                            case 2:

                                Console.Write("Nuevo tipo de animal: ");
                                DatosVeterinaria.tipoAnimal[i] = Console.ReadLine();

                                Console.WriteLine("Tipo actualizado correctamente");
                                break;

                            case 3:

                                Console.Write("Nueva raza: ");
                                DatosVeterinaria.raza[i] = Console.ReadLine();

                                Console.WriteLine("Raza actualizada correctamente");
                                break;

                            case 4:

                                Console.Write("Nueva edad: ");
                                DatosVeterinaria.edad[i] = int.Parse(Console.ReadLine());

                                Console.WriteLine("Edad actualizada correctamente");
                                break;

                            case 5:

                                Console.Write("Nuevo peso: ");
                                DatosVeterinaria.peso[i] = double.Parse(Console.ReadLine());

                                Console.WriteLine("Peso actualizado correctamente");
                                break;

                            case 6:

                                Console.Write("Nuevo dueño: ");
                                DatosVeterinaria.nombreDueño[i] = Console.ReadLine();

                                Console.WriteLine("Dueño actualizado correctamente");
                                break;

                            case 7:

                                Console.Write("Nuevo teléfono: ");
                                DatosVeterinaria.telefono[i] = Console.ReadLine();

                                Console.WriteLine("Teléfono actualizado correctamente");
                                break;

                            case 8:

                                Console.WriteLine("Saliendo del menú de edición...");
                                break;

                            default:

                                Console.WriteLine("Opción inválida");
                                break;
                        }

                        Console.WriteLine("\nPresione una tecla para continuar...");
                        Console.ReadKey();

                    } while (opcion != 8);

                    break;
                }
            }

            // Si no se encontró
            if (!encontrada)
            {
                Console.WriteLine("\nMascota no encontrada");
                Console.ReadKey();
            }
        }
    }
}
