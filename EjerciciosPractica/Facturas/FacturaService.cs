using System;

namespace EjerciciosPractica.Facturas
{
    public class FacturaService
    {
        private List<Factura> facturas = new List<Factura>();

        public void AgregarFactura(Factura factura)
        {

            if(BuscarFacturaPorNumero(factura.Numero) != null)

                throw new ArgumentException("La factura que desea ingresar ya existe...");

            facturas.Add(factura);
                          
        }

        public List<Factura> ObtenerFacturas()
        {
            return new List<Factura>(facturas);
        }

        public Factura? BuscarFacturaPorNumero(int numero)
        {
            foreach (Factura fac in facturas)
            {
                if (fac.Numero == numero)
                    return fac;
            }

            return null;
        }

        public bool EliminarFactura(int numero)
        {
            Factura? encontrada = BuscarFacturaPorNumero(numero);

            if (encontrada == null)
                return false;

            facturas.Remove(encontrada);
            return true;
        }

    }
}
