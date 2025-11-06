using SegundoParicalSimulacro.Models;
using System;

namespace SegundoParicalSimulacro.Vistas
{
    public class PedidoView
    {
        public void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE PEDIDOS ===");
            Console.WriteLine("1. Agregar producto al pedido");
            Console.WriteLine("2. Configurar datos del cliente");
            Console.WriteLine("3. Seleccionar tipo de envío");
            Console.WriteLine("4. Confirmar pedido");
            Console.WriteLine("5. Ver pedidos guardados");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
        }

        public void MostrarError(string mensaje)
        {
            Console.WriteLine($"❌ {mensaje}");
        }

        public void MostrarExito(string mensaje)
        {
            Console.WriteLine($"✅ {mensaje}");
        }

        public void MostrarMensaje(string mensaje)
        {
            Console.WriteLine(mensaje);
        }

        public string LeerEntrada(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        public void MostrarResumenPedido(Pedido pedido)
        {
            Console.WriteLine("\n--- RESUMEN DEL PEDIDO ---");
            Console.WriteLine($"Cliente: {pedido.Cliente}");
            Console.WriteLine($"Dirección: {pedido.Direccion}");
            Console.WriteLine($"Tipo de envío: {pedido.TipoEnvio}");
            Console.WriteLine("\nProductos:");
            foreach (var producto in pedido.Productos)
            {
                Console.WriteLine($"  - {producto}");
            }
            Console.WriteLine($"\nSubtotal: ${pedido.Subtotal}");
            Console.WriteLine($"Costo envío: ${pedido.CostoEnvio}");
            Console.WriteLine($"TOTAL: ${pedido.Total}");
        }
    }
}