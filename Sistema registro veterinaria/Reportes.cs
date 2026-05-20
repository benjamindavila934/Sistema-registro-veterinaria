using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaVeterinaria
{
    internal class Reportes
    {
        public static void MostrarRegistros()
        {
            Console.Clear();

            Console.WriteLine("===== REGISTRO DE MASCOTAS =====\n");

            // Verificar si hay mascotas registradas
            if (DatosVeterinaria.contadorMascotas == 0)
            {
                Console.WriteLine("No hay mascotas registradas");
                Console.ReadKey();
                return;
            }

            // Recorrer mascotas
            for (int i = 0; i < DatosVeterinaria.contadorMascotas; i++)
            {
                Console.WriteLine("======================================");
                Console.WriteLine("Mascota #" + (i + 1));
                Console.WriteLine("======================================");

                Console.WriteLine("Nombre: " + DatosVeterinaria.nombreMascota[i]);
                Console.WriteLine("Tipo: " + DatosVeterinaria.tipoAnimal[i]);
                Console.WriteLine("Raza: " + DatosVeterinaria.raza[i]);
                Console.WriteLine("Edad: " + DatosVeterinaria.edad[i]);
                Console.WriteLine("Peso: " + DatosVeterinaria.peso[i] + " kg");
                Console.WriteLine("Dueño: " + DatosVeterinaria.nombreDueño[i]);
                Console.WriteLine("Teléfono: " + DatosVeterinaria.telefono[i]);

                // Mostrar vacunas

                Console.WriteLine("\nVACUNAS:");

                bool tieneVacunas = false;

                for (int j = 0; j < 3; j++)
                {
                    if (!string.IsNullOrEmpty(DatosVeterinaria.vacunas[i, j]))
                    {
                        Console.WriteLine("- " + DatosVeterinaria.vacunas[i, j]);
                        tieneVacunas = true;
                    }
                }

                // Si no tiene vacunas
                if (!tieneVacunas)
                {
                    Console.WriteLine("No tiene vacunas registradas");
                }

                // Mostrar citas
                Console.WriteLine("\nCITA:");

                //aqui es para saber si la vacuna tiene informacion guardada.
            
                if (!string.IsNullOrEmpty(DatosVeterinaria.citas[i, 0]))
                {
                    Console.WriteLine("Fecha: " + DatosVeterinaria.citas[i, 0]);
                    Console.WriteLine("Motivo: " + DatosVeterinaria.citas[i, 1]);
                }
                else
                {
                    Console.WriteLine("No tiene citas registradas");
                }

                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}