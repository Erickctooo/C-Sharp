using System;
using System.Collections.Generic;
using System.Text;

namespace Ciclos
{
    public class Foreach
    {
        static void Main(string[] args)
        {
            List<string> list = new List<string> { "Erick ","Rene ","Jacqueline "};

            foreach (var nombre in list)
            {
                Console.Write(nombre);
 
            }
        }
    }
}
