using SegundoParicalSimulacro.Interfaces;
using SegundoParicalSimulacro.Models;
using System;

namespace SegundoParicalSimulacro.Services.Observers
{
    public class ClienteObserver : IPedidoObserver
    {
        public void Actualizar(Pedido pedido)
        {
            Console.WriteLine($"\n[NOTIFICACIÓN CLIENTE] ¡Hola {pedido.Cliente}! Tu pedido ha sido confirmado.");
            Console.WriteLine($"Total: ${pedido.Total} - Tipo: {pedido.TipoEnvio}");
            Console.WriteLine($"Dirección de envío: {pedido.Direccion}");
        }
    }

    public class LogisticaObserver : IPedidoObserver
    {
        public void Actualizar(Pedido pedido)
        {
            Console.WriteLine($"\n[NOTIFICACIÓN LOGÍSTICA] Nuevo pedido para procesar.");
            Console.WriteLine($"Cliente: {pedido.Cliente} - Productos: {pedido.Productos.Count}");
            Console.WriteLine($"Tipo de envío: {pedido.TipoEnvio} - Costo: ${pedido.CostoEnvio}");
        }
    }
}