using System;
using System.Linq;

namespace EjerciciosPractica.Facturas
{
    public class FacturaService : IFacturaService
    {
        private List<Factura> facturas = new List<Factura>();

        public void AgregarFactura(Factura factura)
        {
            if(facturas.Any(f => f.Numero == factura.Numero)){
                throw new ArgumentException("La factura que desea ingresar ya existe...");
            }
            if (factura.Cliente == null)
                throw new ArgumentException("Error al Ingresar al cliente");


            facturas.Add(factura);

        }

        public List<Factura> ObtenerFacturas()
        {
            return new List<Factura>(facturas);
        }

        public Factura? BuscarFacturaPorNumero(int numero)
        {

            return facturas.FirstOrDefault(f => f.Numero == numero); 
            
        }

        public bool EliminarFactura(int numero)
        {
            Factura? encontrada = BuscarFacturaPorNumero(numero);

            if (encontrada == null)
                return false;

            facturas.Remove(encontrada);
            return true;
        }

        public List<Factura> ObtenerFacturasPorEstado(string estado)
        {

            return facturas.Where(f => f.Estado == estado).ToList();
        }

        public List<Factura> ObtenerFacturasOrdenadasPorNumero()
        {
            return facturas.OrderBy(f => f.Numero).ToList();
        }

        //public List<string> ObtenerClientes()
        //{
        //    return facturas.Select(f => f.Cliente).ToList();
        //}

        //public List<string> ObtenerClientesDeFacturasPendientes()
        //{
        //    return facturas.Where(f => f.Estado.Equals("Pendiente",StringComparison.OrdinalIgnoreCase))
        //                   .OrderBy(f => f.Numero)
        //                   .Select(f => f.Cliente)
        //                   .ToList();
        //}

    }
}
