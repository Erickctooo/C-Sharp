using System;

namespace EjerciciosPractica.Facturas
{
    public class Factura
    {
        public int Numero { get; private set; }
        public string Cliente { get; private set; }
        public DateTime Fecha { get; private set; }
        public decimal MontoNeto { get; private set; }
        public decimal Iva { get; private set; }
        public string Estado { get; private set; }

        public Factura(int numero, string cliente, decimal montoNeto, string estado)
        {
            if (numero <= 0) throw new ArgumentException("El número debe ser mayor a 0.");
            if (string.IsNullOrWhiteSpace(cliente)) throw new ArgumentException("El cliente no puede estar vacío.");
            if (montoNeto <= 0) throw new ArgumentException("El monto neto debe ser mayor a 0.");
            if (string.IsNullOrWhiteSpace(estado)) throw new ArgumentException("El estado no puede estar vacío.");

            if (!estado.Equals("Pendiente", StringComparison.OrdinalIgnoreCase) &&
                !estado.Equals("Pagada", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Estado inválido. Escribe Pendiente o Pagada.");

            Numero = numero;
            Cliente = cliente;
            MontoNeto = montoNeto;
            Iva = 0.19m;
            Fecha = DateTime.Now;

            estado = char.ToUpper(estado[0]) + estado.Substring(1).ToLower();
            Estado = estado;
        }

        public decimal CalcularTotal()
        {
            return MontoNeto + (MontoNeto * Iva);
        }

        public void CambiarEstado(string nuevoEstado)
        {
            if (string.IsNullOrWhiteSpace(nuevoEstado))
                throw new ArgumentException("Estado inválido (no puede estar vacío).");

            if (!nuevoEstado.Equals("Pendiente", StringComparison.OrdinalIgnoreCase) &&
                !nuevoEstado.Equals("Pagada", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Estado inválido. Escribe Pendiente o Pagada.");

            if (nuevoEstado.Equals(Estado, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("El nuevo estado debe ser distinto al estado actual.");

            nuevoEstado = char.ToUpper(nuevoEstado[0]) + nuevoEstado.Substring(1).ToLower();
            Estado = nuevoEstado;
        }
    }
}