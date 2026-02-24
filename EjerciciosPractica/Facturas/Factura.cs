using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EjerciciosPractica.Facturas
{
    public class Factura
    {
        public int Numero { get; set; }
        public string Cliente { get; set; }
        public DateTime Fecha { get; set; }
        public decimal MontoNeto { get; set; }
        public decimal Iva { get; set; }
        public string Estado { get; set; }

        //public Factura(int numero, string cliente, DateTime fecha, decimal montoNeto, decimal iva, string estado)
        //{
        //    if (numero <= 0) throw new ArgumentException("El número debe ser mayor a 0.");
        //    if (string.IsNullOrWhiteSpace(cliente)) throw new ArgumentException("El cliente no puede estar vacío.");
        //    if (montoNeto <= 0) throw new ArgumentException("El monto neto debe ser mayor a 0.");
        //    if (iva < 0 || iva > 1) throw new ArgumentException("El IVA debe estar entre 0 y 1 (ej: 0.19).");
        //    if (string.IsNullOrWhiteSpace(estado)) throw new ArgumentException("El estado no puede estar vacío.");

        //    Numero = numero;
        //    Cliente = cliente;
        //    Fecha = fecha;
        //    MontoNeto = montoNeto;
        //    Iva = iva;
        //    Estado = estado;
        //}
        
        public Factura(int numero, string cliente, decimal montoNeto, string estado )
        {
            if (numero <= 0) throw new ArgumentException("El número debe ser mayor a 0."); //throw = “lanzo el error”
            if (string.IsNullOrWhiteSpace(cliente)) throw new ArgumentException("El cliente no puede estar vacío.");
            if (montoNeto <= 0) throw new ArgumentException("El monto neto debe ser mayor a 0.");
            if (string.IsNullOrWhiteSpace(estado)) throw new ArgumentException("El estado no puede estar vacío.");

            Numero = numero;
            Cliente = cliente;
            MontoNeto = montoNeto;
            Estado = estado;
            Iva = 0.19m;
            Fecha = DateTime.Now;
        }


        public decimal CalcularTotal()
        {
            return MontoNeto + (MontoNeto * Iva);
        }
    }
}
