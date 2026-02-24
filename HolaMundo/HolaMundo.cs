using System;
using System.Collections.Generic;
using System.Text;

namespace HolaMundo
{
    public class HolaMundo
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hola Mundo");

            Console.Write("Ingresa tu nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingresa el primer número: ");
            int numero1 = int.Parse(Console.ReadLine());

            Console.Write("Ingresa el segundo número: ");
            int numero2 = int.Parse(Console.ReadLine());

            int suma = numero1 + numero2;


            string resultado = suma >= 10 ? "Resultado Alto" : "Resultado Bajo"; //Operador Ternario

            Console.Write($"Hola {nombre}, la suma es {suma}, {resultado}");

        }


    }
}
