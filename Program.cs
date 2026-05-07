using System.Diagnostics;
using AlgoritmosOrdenamientoYBusqueda_2026_II;

int[] A = MuestraArreglo.GeneradorVectores(1000);


Console.WriteLine("Arreglo original"  );
MuestraArreglo.MostrarArreglos(A);


/*
Console.WriteLine("Ingresa un dato a buscar ");
int dato = int.Parse(Console.ReadLine());


int busqueda = Busqueda.BusquedaSecuencial(A, dato);

if (busqueda >= 0)
{
    Console.WriteLine($"El elemento se encuentra en la posición: {busqueda}  ");
}
else
{
    Console.WriteLine("Dato no encontrado");
}

*/


Console.WriteLine("Arreglo Ordenado");

Stopwatch sw = new Stopwatch();

sw.Start();
Ordenamiento.BurbujaDesc(A);
sw.Stop();

Console.WriteLine($"Tiempo de respuesta : {sw.ElapsedMilliseconds} ms " );

