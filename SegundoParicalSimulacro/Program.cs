using SegundoParicalSimulacro.Controllers;
using SegundoParicalSimulacro.Services;
using SegundoParicalSimulacro.Services.Builders;
using SegundoParicalSimulacro.Services.Observers;
using SegundoParicalSimulacro.Vistas;
using System;

namespace SegundoParicalSimulacro
{
    class Program
    {
        static void Main(string[] args)
        {
            // Configuración simple
            var pedidoBuilder = new PedidoBuilder();
            var pedidoService = new PedidoService();
            var pedidoView = new PedidoView();

            // Registrar observadores
            pedidoService.AgregarObserver(new ClienteObserver());
            pedidoService.AgregarObserver(new LogisticaObserver());

            // Crear controlador
            var controller = new PedidoController(pedidoBuilder, pedidoService, pedidoView);

            // Ejecutar
            controller.Ejecutar();
        }
    }
}