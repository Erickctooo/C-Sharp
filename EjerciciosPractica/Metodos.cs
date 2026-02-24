
namespace EjerciciosPractica
{
    public class Metodos
    {

        static int LeerEntero()
        {
            while (true)
            {
                Console.Write("Ingresa un número entero: ");

                if (int.TryParse(Console.ReadLine(), out int x))
                    return x;

                Console.WriteLine("Incorrecto. Ingresa un número válido.");
            }
        }

        static decimal LeerDecimalPositivo()
        {
            while (true)
            {
                Console.Write("Ingresa un número decimal (> 0): ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal x))
                {
                    Console.WriteLine("Incorrecto. Ingresa un número válido.");
                    continue;
                }

                if (x <= 0)
                {
                    Console.WriteLine("El número debe ser mayor que 0.");
                    continue;
                }

                return x;
            }
        }

        //static void Main(string[] args)
        //{
        //    //int numero = LeerEntero();
        //    //Console.Write($"El número ingresado es: {numero}");

        //    decimal numero = LeerDecimalPositivo();
        //    Console.Write($"El numero Ingresado es : {numero}");


        //}
    }
}
