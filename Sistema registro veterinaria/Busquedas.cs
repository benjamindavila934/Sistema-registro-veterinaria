using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaVeterinaria
{
    internal class Busquedas
    {
        public static void BuscarMascota()
        {
            Console.Clear();

            Console.WriteLine("===== BUSCAR MASCOTA =====\n");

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

            // Recorrer registros
            for (int i = 0; i < DatosVeterinaria.contadorMascotas; i++)
            {
                if (DatosVeterinaria.nombreMascota[i].ToLower() == nombreBuscar.ToLower())
                {
                    Console.WriteLine("\nMascota encontrada");
                    Console.WriteLine("--------------------------------");

                    Console.WriteLine("Nombre: " + DatosVeterinaria.nombreMascota[i]);
                    Console.WriteLine("Tipo: " + DatosVeterinaria.tipoAnimal[i]);
                    Console.WriteLine("Raza: " + DatosVeterinaria.raza[i]);
                    Console.WriteLine("Edad: " + DatosVeterinaria.edad[i]);
                    Console.WriteLine("Peso: " + DatosVeterinaria.peso[i] + " kg");
                    Console.WriteLine("Dueño: " + DatosVeterinaria.nombreDueño[i]);
                    Console.WriteLine("Teléfono: " + DatosVeterinaria.telefono[i]);

                    encontrada = true;
                    break;
                }
            }

            // Si no se encontró
            if (!encontrada)
            {
                Console.WriteLine("\nMascota no encontrada");
            }

            Console.ReadKey();
        }
    }
}
