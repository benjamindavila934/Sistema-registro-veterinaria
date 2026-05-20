using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaVeterinaria
{
    internal class Vacunas
    {
        public static void RegistrarVacunas()
        {
            Console.Clear();

            Console.WriteLine("===== REGISTRO DE VACUNAS =====\n");

            // Verificar registros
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

                    Console.WriteLine("\nMascota encontrada");
                    Console.WriteLine("-----------------------------");

                    // Registrar vacunas
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write("Ingrese vacuna #" + (j + 1) + ": ");
                        DatosVeterinaria.vacunas[i, j] = Console.ReadLine();
                    }

                    Console.WriteLine("\nVacunas registradas correctamente");
                    break;
                }
            }

            // Si no existe vacunas registradas
            if (!encontrada)
            {
                Console.WriteLine("\nMascota no encontrada");
            }

            Console.ReadKey();
        }
    }
}
