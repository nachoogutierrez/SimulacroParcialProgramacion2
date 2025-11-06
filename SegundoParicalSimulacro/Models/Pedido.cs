using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Linq;
namespace SegundoParicalSimulacro.Models
{
    public class Pedido
    {
        public List<Producto> Productos { get; set; } = new List<Producto>();
        public string Cliente { get; set; }
        public string Direccion { get; set; }
        public decimal Subtotal { get; set; }
        public decimal CostoEnvio { get; set; }
        public decimal Total { get; set; }
        public string TipoEnvio { get; set; }
        public DateTime FechaCreacion { get; set; }

        [JsonConstructor]
        public Pedido() { }

        public Pedido(List<Producto> productos, string cliente, string direccion, decimal costoEnvio, string tipoEnvio)
        {
            Productos = productos;
            Cliente = cliente;
            Direccion = direccion;
            CostoEnvio = costoEnvio;
            TipoEnvio = tipoEnvio;
            FechaCreacion = DateTime.Now;
            CalcularTotales();
        }

        public void CalcularTotales()
        {
            Subtotal = Productos.Sum(p => p.GetSubtotal());
            Total = Subtotal + CostoEnvio;
        }

        public override string ToString()
        {
            return $"Pedido de {Cliente} - Total: ${Total} ({TipoEnvio})";
        }
    }
}