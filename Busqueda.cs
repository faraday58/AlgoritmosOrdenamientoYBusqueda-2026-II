using System;

namespace AlgoritmosOrdenamientoYBusqueda_2026_II
{
    public static class Busqueda
    {
        public static int BusquedaSecuencial(int[] A, int X  )
        {
            int N = A.Length;

            for ( int i = 0; i < N; i++)
            {
                if (A[i] == X)
                {
                    return i;
                }
            }

            return -1;


        }


    }
}
