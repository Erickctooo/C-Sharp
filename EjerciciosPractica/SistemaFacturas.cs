using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosPractica
{
    public class SistemaFacturas
    {
        //static void Main(string[] args)
        //{
        //    List<decimal> montosFacturas = new List<decimal>();

        //    while (true)
        //    {
        //        Console.WriteLine("Ingresar Montos de la facturas, (Ingresar 0 para terminar)... ");

        //        if(!decimal.TryParse(Console.ReadLine(), out decimal montoFactura))
        //        {
        //            Console.WriteLine("Monto Incorrecto...");
        //            continue;
        //        }
        //        if (montoFactura == 0)
        //            break;

        //        montosFacturas.Add(montoFactura);
        //    }

        //    if (montosFacturas.Count == 0)
        //    {
        //        Console.WriteLine("No ingresaste Montos");
        //        return;     
        //    }

        //    decimal mayorMonto = montosFacturas[0];
        //    decimal menorMonto = montosFacturas[0];
        //    decimal promedio = 0;
        //    decimal totalFacturado = 0;

        //    foreach ( decimal item in montosFacturas)
        //    {
        //        totalFacturado += item;

        //        if (item > mayorMonto) mayorMonto = item;
        //        if (item < menorMonto) menorMonto = item;
        //    }

        //    promedio = (totalFacturado / montosFacturas.Count);

        //    Console.WriteLine($"El total factura es de : {totalFacturado}");
        //    Console.WriteLine($"El monto mayor es: {mayorMonto}");
        //    Console.WriteLine($"El monto menor es: {menorMonto}");
        //    Console.WriteLine($"El promedio es: {promedio}");

        //}
    }
}
