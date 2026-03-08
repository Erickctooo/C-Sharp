using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosPractica.Facturas
{
    public interface IFacturaService
    {
        void AgregarFactura(Factura factura);

        List<Factura> ObtenerFacturas();

        Factura? BuscarFacturaPorNumero(int numero);

        bool EliminarFactura(int numero);

        List<Factura> ObtenerFacturasPorEstado(string estado);
        List<Factura> ObtenerFacturasOrdenadasPorNumero();
        //List<string> ObtenerClientes();
        //List<string> ObtenerClientesDeFacturasPendientes();
    }
}
