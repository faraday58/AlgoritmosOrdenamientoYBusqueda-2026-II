using System;

namespace AlgoritmosOrdenamientoYBusqueda_2026_II
{
    public static class Ordenamiento
    {

        public static void BurbujaDesc( int[] A )
        {
            int N = A.Length;

            // A = [ 20, 9 , 10, 8, 12]
            for ( int i =0; i < N; i ++ )
            {
                for(int j = 0; j < N-1; j++)
                {                    
                    int aux = 0;
                    if (A[j] < A[j + 1]  ) // Se realiza intercambio
                    {
                        aux = A[j];
                        A[j] = A[j+1];
                        A[j + 1] = aux;
                    }
                }

            }

        }
    }
}
