using SegundoParicalSimulacro.Interfaces;
using SegundoParicalSimulacro.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using SegundoParicalSimulacro.Interfaces;
using SegundoParicalSimulacro.Models;

namespace SegundoParicalSimulacro.Services.Builders
{
    public class PedidoBuilder : IPedidoBuilder
    {
        private List<Producto> _productos = new List<Producto>();
        private string _cliente;
        private string _direccion;
        private IEnvioStrategy _estrategiaEnvio;

        public IPedidoBuilder AgregarProducto(Producto producto)
        {
            _productos.Add(producto);
            return this;
        }

        public IPedidoBuilder SetCliente(string cliente)
        {
            _cliente = cliente;
            return this;
        }

        public IPedidoBuilder SetDireccion(string direccion)
        {
            _direccion = direccion;
            return this;
        }

        public IPedidoBuilder SetEstrategiaEnvio(IEnvioStrategy estrategia)
        {
            _estrategiaEnvio = estrategia;
            return this;
        }

        public Pedido Build()
        {
            if (_productos.Count == 0)
                throw new InvalidOperationException("El pedido debe tener al menos un producto");

            if (string.IsNullOrEmpty(_cliente))
                throw new InvalidOperationException("El cliente es requerido");

            if (string.IsNullOrEmpty(_direccion))
                throw new InvalidOperationException("La dirección es requerida");

            if (_estrategiaEnvio == null)
                throw new InvalidOperationException("La estrategia de envío es requerida");

            var subtotal = _productos.Sum(p => p.GetSubtotal());
            var costoEnvio = _estrategiaEnvio.CalcularCosto(subtotal);

            return new Pedido(_productos, _cliente, _direccion, costoEnvio, _estrategiaEnvio.Nombre);
        }

        public void Reset()
        {
            _productos.Clear();
            _cliente = null;
            _direccion = null;
            _estrategiaEnvio = null;
        }
    }
}
