using System;

namespace EjerciciosPractica.Facturas
{
    public class FacturaService
    {
        private List<Factura> facturas = new List<Factura>();

        public void AgregarFactura(Factura factura)
        {
            facturas.Add(factura);
        }

        public List<Factura> ObtenerFacturas()
        {
            return facturas;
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

    }
}
