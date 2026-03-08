using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosPractica.Facturas
{
    public class Cliente
    {
        public string Nombre { get; private set; }
        public string Rut { get; private set; }

        public Cliente(string nombre, string rut)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del cliente no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(rut))
                throw new ArgumentException("El rut del cliente no puede estar vacío.");

            Nombre = nombre;
            Rut = rut;
        }
    }
}
