using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosPractica
{
    public class EjercicioLista
    {
        //static void Main(string[] args)
        //{
        //    List<int> numeros = new List<int>();

        //    // 1) Pedir números hasta que ingrese 0
        //    while (true)
        //    {
        //        Console.Write("Ingresa un número (0 para terminar): ");

        //        if (!int.TryParse(Console.ReadLine(), out int n))
        //        {
        //            Console.WriteLine("Entrada inválida.");
        //            continue;
        //        }

        //        if (n == 0)
        //            break;

        //        numeros.Add(n);
        //    }

        //    // 2) Validar lista vacía
        //    if (numeros.Count == 0)
        //    {
        //        Console.WriteLine("No ingresaste números.");
        //        return;
        //    }

        //    // 3) Inicializar mayor, menor y suma usando el primer elemento
        //    int mayor = numeros[0];
        //    int menor = numeros[0];
        //    int suma = 0;

        //    // 4) Recorrer la lista y actualizar mayor, menor y suma
        //    foreach (int x in numeros)
        //    {
        //        suma += x;

        //        if (x > mayor) mayor = x;
        //        if (x < menor) menor = x;
        //    }

        //    // 5) Calcular promedio (ojo con división entera)
        //     double promedio = (double)suma / numeros.Count;

        //    // 6) Mostrar resultados
        //     Console.WriteLine($"mayor: {mayor}");
        //     Console.WriteLine($"menor: {menor}");
        //     Console.WriteLine($"Suma:  {suma }");
        //     Console.WriteLine($"promedio: {promedio}");
        //}
    }
}
