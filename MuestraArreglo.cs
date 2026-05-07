using System;

namespace AlgoritmosOrdenamientoYBusqueda_2026_II
{
    public static class MuestraArreglo
    {

        public static void MostrarArreglos(int[] A)
        {
            foreach ( int v in A)
            {
                Console.Write($" {v} ");
            }
            Console.WriteLine();
        }

        public static int[] GeneradorVectores(int N)
        {
            int[] A = new int[N];

            Random rand = new Random();

            for (int i = 0; i < N; i++)
            {
                A[i] = (int)(rand.NextDouble() * 10000);
            }
            return A;
        }
    }
}
