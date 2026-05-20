using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaVeterinaria
{
    internal class DatosVeterinaria
    {
        // Cantidad máxima de mascotas
        public static int MAX = 50;

        // Contador de registros
        public static int contadorMascotas = 0;

        // VECTORES
        public static string[] nombreMascota = new string[MAX];
        public static string[] tipoAnimal = new string[MAX];
        public static string[] raza = new string[MAX];
        public static int[] edad = new int[MAX];
        public static double[] peso = new double[MAX];
        public static string[] nombreDueño = new string[MAX];
        public static string[] telefono = new string[MAX];

        // MATRIZ DE VACUNAS
        // Filas = mascotas
        // Columnas = vacunas
        public static string[,] vacunas = new string[MAX, 3];

        // MATRIZ DE CITAS
        // Columna 0 = fecha
        // Columna 1 = motivo
        public static string[,] citas = new string[MAX, 2];
    }
}
