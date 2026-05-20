using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaVeterinaria
{
    internal class RegistroMascotas
    {
        public static void RegistrarMascota()
        {
            Console.Clear();

            // Validar si hay espacio para registrar mas mascotas
            if (DatosVeterinaria.contadorMascotas >= DatosVeterinaria.MAX)
            {
                Console.WriteLine("No hay espacio para más mascotas");
                Console.ReadKey();
                return;
            }

            int i = DatosVeterinaria.contadorMascotas;

            //Se registran y se guardan los datos 

            Console.WriteLine("===== REGISTRO DE MASCOTAS =====");

            Console.Write("Nombre de la mascota: ");
            DatosVeterinaria.nombreMascota[i] = Console.ReadLine();

            Console.Write("Tipo de animal: ");
            DatosVeterinaria.tipoAnimal[i] = Console.ReadLine();

            Console.Write("Raza: ");
            DatosVeterinaria.raza[i] = Console.ReadLine();

            Console.Write("Edad: ");
            DatosVeterinaria.edad[i] = int.Parse(Console.ReadLine());

            Console.Write("Peso: ");
            DatosVeterinaria.peso[i] = double.Parse(Console.ReadLine());

            Console.Write("Nombre del dueño: ");
            DatosVeterinaria.nombreDueño[i] = Console.ReadLine();

            Console.Write("Teléfono: ");
            DatosVeterinaria.telefono[i] = Console.ReadLine();

            DatosVeterinaria.contadorMascotas++;

            Console.WriteLine("\nMascota registrada correctamente");
            Console.ReadKey();
        }
    }
}
