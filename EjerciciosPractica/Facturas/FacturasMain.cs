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
            int numBuscado;
            //Factura? encontrada = null; //Variable para guardar la factura encontrada; por ahora está vacía

            while (true)
            {
                Console.WriteLine("\n1. Crear factura");
                Console.WriteLine("2. Listar facturas");
                Console.WriteLine("3. Buscar factura por número");
                Console.WriteLine("4. Cambiar estado de factura");
                Console.WriteLine("5. Eliminar factura");
                Console.WriteLine("6. Salir");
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
                                estadoFactura = (Console.ReadLine() ?? "").Trim();

                                if (string.IsNullOrWhiteSpace(estadoFactura))
                                {
                                    Console.WriteLine("Estado inválido (no puede estar vacío).");
                                    continue;
                                }

                                if (estadoFactura.Equals("Pendiente", StringComparison.OrdinalIgnoreCase) ||
                                    estadoFactura.Equals("Pagada", StringComparison.OrdinalIgnoreCase))
                                {
                                    break;
                                }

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
                        {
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
                        }

                    case 3:
                        {
                            if (facturas.Count == 0)
                            {
                                Console.WriteLine("No hay facturas registradas.");
                                break;
                            }

                            Console.Write("Ingrese el número de factura a buscar: ");
                            if (!int.TryParse(Console.ReadLine(), out numBuscado))
                            {
                                Console.WriteLine("Número inválido.");
                                break;
                            }

                            Factura? encontrada = null; //Variable para guardar la factura encontrada; por ahora está vacía
                            encontrada = null;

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
                        {
                            if (facturas.Count == 0)
                            {
                                Console.WriteLine("No hay facturas registradas.");
                                break;
                            }

                            Console.Write("Ingrese el numero de la factura a buscar: ");
                            if (!int.TryParse(Console.ReadLine(), out numBuscado))
                            {
                                Console.WriteLine("Número inválido.");
                                break;
                            }

                            Factura? encontrada = null; //Variable para guardar la factura encontrada; por ahora está vacía

                            encontrada = null;

                            foreach (Factura fac in facturas)
                            {
                                if(fac.Numero == numBuscado)
                                { 
                                    encontrada = fac; 
                                    break;
                                }
                                   
                            }
                            if (encontrada != null)
                            {
                                
                                Console.WriteLine("Factura encontrada");

                                string nuevoEstado;
                                while (true)
                                {
                                    Console.Write("Ingresar nuevo estado (Pendiente/Pagada): ");
                                    nuevoEstado = Console.ReadLine() ?? "";

                                    if (!string.IsNullOrWhiteSpace(nuevoEstado))
                                    {
                                        if (!nuevoEstado.Equals(encontrada.Estado, StringComparison.OrdinalIgnoreCase))
                                        {
                                            if (nuevoEstado.Equals("Pendiente", StringComparison.OrdinalIgnoreCase) || nuevoEstado.Equals("Pagada", StringComparison.OrdinalIgnoreCase))
                                            {
                                                encontrada.Estado = nuevoEstado;
                                                Console.WriteLine("Estado Actualizado correctamente.");
                                                break;
                                            }
                                            Console.WriteLine("Estado inválido. Escribe Pendiente o Pagada.");
                                        }
                                        else if(nuevoEstado == encontrada.Estado)
                                            Console.WriteLine("El nuevo estado debe ser distinto al estado actual de la factura.");
                                        
                                    }
                                    else if(string.IsNullOrWhiteSpace(nuevoEstado))
                                        Console.WriteLine("Estado invalido. No puede estar vacio");
                                }
                            }
                            else
                                Console.WriteLine("Factura no encontrada");
                            break;
                        }

                    case 5:
                        {
                            if (facturas.Count == 0)
                            {
                                Console.WriteLine("No hay facturas registradas.");
                                break;
                            }
                            Console.Write("Ingrese el numero de la factura a eliminar: ");
                            if (!int.TryParse(Console.ReadLine(), out numBuscado))
                            {
                                Console.WriteLine("Número inválido.");
                                break;
                            }

                            Factura? encontrada = null;

                            foreach (Factura fac in facturas)
                            {
                                if(fac.Numero == numBuscado)
                                {
                                    encontrada = fac;
                                    break;
                                }
                            }

                            if(encontrada != null)
                            {
                                Console.WriteLine("Factura encontrada");
                                Console.WriteLine("------------------");
                                Console.WriteLine("Eliminando factura");
                                facturas.Remove(encontrada);
                                Console.WriteLine("Factura eliminada");

                                break;
                            }
                            else
                                Console.WriteLine("Factura no encontrada");
                            break;
                        }
                            
                    case 6:
                        {
                            Console.WriteLine("Saliendo del sistema...");
                            return;

                        }
                    default:
                        Console.WriteLine("Opción no válida. Elige una opción del menú.");
                        break;
                }
            }
        }
    }
}
