using System;
using System.Collections.Generic;
using System.Text;


namespace EjerciciosPractica.Facturas
{
    public class FacturasMain
    {
       
        static void Main(string[] args)
        {
            IFacturaService service = new FacturaService();

            int numBuscado;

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

                            //Numero factura
                            int numeroFactura;
                            while (true)
                            {
                                Console.Write("Ingresar Número de factura: ");
                                if (int.TryParse(Console.ReadLine(), out numeroFactura) && numeroFactura > 0)
                                    break;

                                Console.WriteLine("Número de factura inválido (debe ser entero > 0).");
                            }
                            //Nombre cliente
                            string nombreCliente;
                            while (true)
                            {
                                Console.Write("Ingresar nombre cliente: ");
                                nombreCliente = Console.ReadLine() ?? "";

                                if (!string.IsNullOrWhiteSpace(nombreCliente))  
                                    break;

                                Console.WriteLine("Nombre de cliente inválido (no puede estar vacío).");
                            }
                            //rut cliente
                            string rutCliente;
                            while (true)
                            {
                                Console.Write("Ingresar rut del cliente: ");
                                rutCliente = Console.ReadLine() ?? "";

                                if (!string.IsNullOrWhiteSpace(rutCliente))
                                    break;

                                Console.WriteLine("Rut del cliente inválido (no puede estar vacío).");
                            }
                            //Monto factura
                            decimal montoFactura;
                            while (true)
                            {
                                Console.Write("Ingresar monto de la factura: ");
                                if (decimal.TryParse(Console.ReadLine(), out montoFactura) && montoFactura > 0)
                                    break;

                                Console.WriteLine("Monto inválido (debe ser decimal > 0).");
                            }
                            //Estado factura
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
                                Cliente c = new Cliente(nombreCliente , rutCliente);
                                Factura f = new Factura(numeroFactura, c , montoFactura, estadoFactura);

                                service.AgregarFactura(f);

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

                            if (service.ObtenerFacturas().Count == 0)
                            {
                                Console.WriteLine("No hay facturas registradas.");
                                break;
                            }

                            foreach (Factura fac in service.ObtenerFacturas())
                            {
                                Console.WriteLine($"N°Factura: {fac.Numero} - {fac.Cliente.Nombre} - {fac.Cliente.Rut} - Total: {fac.CalcularTotal()} - Estado: {fac.Estado}");
                            }
                            break;
                        }

                    case 3:
                        {
                            if (service.ObtenerFacturas().Count == 0)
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


                            Factura? encontrada = service.BuscarFacturaPorNumero(numBuscado);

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
                            if (service.ObtenerFacturas().Count == 0)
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

                            Factura? encontrada = service.BuscarFacturaPorNumero(numBuscado);

                            if (encontrada == null)
                            {
                                Console.WriteLine("Factura no encontrada.");
                                break;
                            }

                            while (true)
                            {
                                Console.Write("Ingrese nuevo estado (Pendiente/Pagada): ");
                                string nuevoEstado = (Console.ReadLine() ?? "").Trim();

                                try
                                {
                                    encontrada.CambiarEstado(nuevoEstado);
                                    Console.WriteLine("Estado actualizado correctamente.");
                                    break;
                                }
                                catch (ArgumentException ex)
                                {
                                    Console.WriteLine($"Error: {ex.Message}");
                                }

                            }

                            break;
                        }

                    case 5:
                        {
                            if (service.ObtenerFacturas().Count == 0)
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

                            if (service.EliminarFactura(numBuscado))
                            {
                                Console.WriteLine("Factura eliminada.");
                            }
                            else
                            {
                                Console.WriteLine("Factura no encontrada.");
                            }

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
