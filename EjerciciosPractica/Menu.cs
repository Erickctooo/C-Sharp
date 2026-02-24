using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosPractica
{
    public class Menu
    {
        //static void Main(string[] args)
        //{
        //    // Variable que controla cuándo salir del menú
        //    bool salir = false;

        //    // El menú se ejecuta al menos una vez
        //    do
        //    {
        //        // Mostrar opciones del menú
        //        Console.WriteLine("\n***** MENÚ *****");
        //        Console.WriteLine("1. Sumar");
        //        Console.WriteLine("2. Restar");
        //        Console.WriteLine("3. Salir");
        //        Console.Write("Ingrese una opción: ");

        //        // Intentamos convertir la opción ingresada a int
        //        // Si falla, mostramos error y volvemos a mostrar el menú
        //        if (!int.TryParse(Console.ReadLine(), out int opcion))
        //        {
        //            Console.WriteLine("Opción inválida.");
        //            continue; // vuelve al inicio del do-while
        //        }

        //        // Evaluamos la opción ingresada
        //        switch (opcion)
        //        {
        //            // Caso 1 y 2 comparten la misma lógica
        //            case 1:
        //            case 2:
        //                int num1, num2;

        //                // Bucle para pedir números hasta que sean válidos
        //                while (true)
        //                {
        //                    Console.Write("Ingrese el primer número: ");
        //                    bool valido1 = int.TryParse(Console.ReadLine(), out num1);

        //                    Console.Write("Ingrese el segundo número: ");
        //                    bool valido2 = int.TryParse(Console.ReadLine(), out num2);

        //                    // Si alguno no es válido, mostramos error y repetimos
        //                    if (!valido1 || !valido2)
        //                    {
        //                        Console.WriteLine("Ingrese valores correctos.");
        //                        continue;
        //                    }

        //                    // Operador ternario:
        //                    // Si opcion == 1 → suma
        //                    // Si opcion == 2 → resta
        //                    int resultado = opcion == 1
        //                        ? num1 + num2
        //                        : num1 - num2;

        //                    // Mostrar resultado
        //                    Console.WriteLine($"Resultado: {resultado}");

        //                    // Salimos del while interno
        //                    break;
        //                }
        //                break;

        //            // Opción salir
        //            case 3:
        //                Console.WriteLine("Saliendo...");
        //                salir = true; // cambia la condición del do-while
        //                break;

        //            // Cualquier otro número
        //            default:
        //                Console.WriteLine("Opción no válida.");
        //                break;
        //        }

        //    } while (!salir);
        //}
    }
}
