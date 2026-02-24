using System;
using System.Collections.Generic;
using System.Text;

namespace EstructurasDeDecisión_condicionales_
{
    public class OperadorTernario
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingresar Edad: ");
            int edad = int.Parse(Console.ReadLine());

            string Resultado = edad >= 18 ? "Es mayor de edad" : "Es menor de edad";

            Console.Write(Resultado);
        }
    }
}
