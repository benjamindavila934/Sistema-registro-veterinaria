using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaVeterinaria
{
    internal class Citas
    {
        public static void AgendarCita()
        {
            Console.Clear();

            Console.WriteLine("===== AGENDAR CITA =====\n");

            // Verificar si hay mascotas registradas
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
                    Console.WriteLine("----------------------------");

                    Console.Write("Ingrese la fecha de la cita: ");
                    DatosVeterinaria.citas[i, 0] = Console.ReadLine();

                    Console.Write("Ingrese el motivo de la cita: ");
                    DatosVeterinaria.citas[i, 1] = Console.ReadLine();

                    Console.WriteLine("\nCita agendada correctamente");
                    break;
                }
            }

            // Si no existe
            if (!encontrada)
            {
                Console.WriteLine("\nMascota no encontrada");
            }

            Console.ReadKey();
        }
    }
}
