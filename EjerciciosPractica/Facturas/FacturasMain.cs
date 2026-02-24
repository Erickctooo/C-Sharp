using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosPractica.Facturas
{
    public class FacturasMain
    {
        static void Main(string[] args)
        {
            List<Factura> facturas = new List<Factura>();
            //Factura f = new Factura();

            //f.Numero = 1;
            //f.Cliente = "Erick San Martin";
            //f.Fecha = DateTime.Now;
            //f.MontoNeto = 100000m;
            //f.Iva = 0.19m;
            //f.Estado = "Pendiente";
            //Console.WriteLine($"El monto total de la factura es {f.CalcularTotal()}");

            while (true)
            {
                Console.WriteLine("\n1. Crear factura");
                Console.WriteLine("2. Listar facturas");
                Console.WriteLine("3. Buscar factura por número");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");


                if (!int.TryParse(Console.ReadLine(), out int opcion))
                {
                    Console.WriteLine("Opción inválida.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        {
                            int numeroFactura;
                            while (true)
                            {
                                Console.Write("Ingresar Número de factura: ");
                                if (int.TryParse(Console.ReadLine(), out numeroFactura) && numeroFactura > 0)
                                    break;

                                Console.WriteLine("Número de factura inválido (debe ser entero > 0).");
                            }

                            string nombreCliente;
                            while (true)
                            {
                                Console.Write("Ingresar nombre cliente: ");
                                nombreCliente = Console.ReadLine() ?? "";

                                if (!string.IsNullOrWhiteSpace(nombreCliente))  // IsNullOrWhiteSpace devuelve true si el string es null, está vacío o contiene únicamente espacios.
                                    break;

                                Console.WriteLine("Nombre de cliente inválido (no puede estar vacío).");
                            }

                            decimal montoFactura;
                            while (true)
                            {
                                Console.Write("Ingresar monto de la factura: ");
                                if (decimal.TryParse(Console.ReadLine(), out montoFactura) && montoFactura > 0)
                                    break;

                                Console.WriteLine("Monto inválido (debe ser decimal > 0).");
                            }

                            string estadoFactura;
                            while (true)
                            {
                                Console.Write("Ingresar estado (Pendiente/Pagada): ");
                                estadoFactura = Console.ReadLine()?? "";

                                if (!string.IsNullOrWhiteSpace(estadoFactura))
                                    break;

                                Console.WriteLine("Estado inválido (no puede estar vacío).");

                                if (estadoFactura.Equals("Pendiente", StringComparison.OrdinalIgnoreCase) || estadoFactura.Equals("Pagada", StringComparison.OrdinalIgnoreCase))
                                    // StringComparison.OrdinalIgnoreCase permite comparar strings sin diferenciar mayúsculas/minúsculas.
                                    break;

                                Console.WriteLine("Estado inválido. Escribe Pendiente o Pagada.");
                            }

                            try
                            {
                                Factura f = new Factura(numeroFactura, nombreCliente, montoFactura, estadoFactura);
                                facturas.Add(f);
                                Console.WriteLine("FACTURA CREADA CON ÉXITO");
                            }
                            catch (ArgumentException ex)
                            {
                                Console.WriteLine($"Error al crear factura: {ex.Message}");
                            }

                            break;
                        }

                    case 2:

                        if (facturas.Count == 0)
                        {
                            Console.WriteLine("No hay facturas registradas.");
                            break;
                        }

                        foreach (Factura fac in facturas)
                        {
                            Console.WriteLine($"N°Factura: {fac.Numero} - {fac.Cliente} - Total: {fac.CalcularTotal()} - Estado: {fac.Estado}");
                        }
                        break;

                    case 3:
                        {
                            if (facturas.Count == 0)
                            {
                                Console.WriteLine("No hay facturas registradas.");
                                break;
                            }

                            Console.Write("Ingrese el número de factura a buscar: ");
                            if (!int.TryParse(Console.ReadLine(), out int numBuscado))
                            {
                                Console.WriteLine("Número inválido.");
                                break;
                            }

                            Factura? encontrada = null;  //Variable para guardar la factura encontrada; por ahora está vacía

                            foreach (Factura fac in facturas)
                            {
                                if (fac.Numero == numBuscado)
                                {
                                    encontrada = fac;
                                    break;
                                }
                            }

                            if (encontrada == null)
                            {
                                Console.WriteLine("Factura no encontrada.");
                                break;
                            }
                            else
                                Console.WriteLine("Factura encontrada");

                            Console.WriteLine("___________________________\n");
                            Console.WriteLine($"N°Factura: {encontrada.Numero}");
                            Console.WriteLine($"Cliente: {encontrada.Cliente}");
                            Console.WriteLine($"Fecha: {encontrada.Fecha}");
                            Console.WriteLine($"Monto neto: {encontrada.MontoNeto}");
                            Console.WriteLine($"IVA: {encontrada.Iva}");
                            Console.WriteLine($"Total: {encontrada.CalcularTotal()}");
                            Console.WriteLine($"Estado: {encontrada.Estado}");
                            break;
                        }

                    case 4:
                        Console.WriteLine("Saliendo del sistema...");
                        return;
                }
            }

        }
    }
}
