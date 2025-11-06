using SegundoParicalSimulacro.Models;
using SegundoParicalSimulacro.Services;
using SegundoParicalSimulacro.Vistas;
using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;

namespace SegundoParicalSimulacro.Controllers
{
    public class PedidoController
    {
        private readonly Interfaces.IPedidoBuilder _pedidoBuilder;
        private readonly PedidoService _pedidoService;
        private readonly PedidoView _view;
        private readonly List<Interfaces.IEnvioStrategy> _estrategiasEnvio;

        public PedidoController(Interfaces.IPedidoBuilder pedidoBuilder, PedidoService pedidoService, PedidoView view)
        {
            _pedidoBuilder = pedidoBuilder;
            _pedidoService = pedidoService;
            _view = view;
            _estrategiasEnvio = new List<Interfaces.IEnvioStrategy>
            {
                new Services.Strategies.MotoEnvioStrategy(),
                new Services.Strategies.CorreoEnvioStrategy(),
                new Services.Strategies.RetiroEnvioStrategy()
            };
        }

        public void Ejecutar()
        {
            while (true)
            {
                _view.MostrarMenu();
                var opcion = _view.LeerEntrada("");

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            AgregarProductoAlPedido();
                            break;
                        case "2":
                            ConfigurarDatosCliente();
                            break;
                        case "3":
                            SeleccionarEnvio();
                            break;
                        case "4":
                            ConfirmarPedido();
                            break;
                        case "5":
                            MostrarPedidosGuardados();
                            break;
                        case "0":
                            _view.MostrarMensaje("¡Hasta luego!");
                            return;
                        default:
                            _view.MostrarError("Opción inválida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _view.MostrarError(ex.Message);
                }

                _view.MostrarMensaje("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }

        public void AgregarProductoAlPedido()
        {
            try
            {
                var nombre = _view.LeerEntrada("Nombre del producto: ");

                var precioInput = _view.LeerEntrada("Precio: ");
                if (!decimal.TryParse(precioInput, out decimal precio) || precio <= 0)
                {
                    _view.MostrarError("Precio inválido. Debe ser un número mayor a 0.");
                    return;
                }

                var cantidadInput = _view.LeerEntrada("Cantidad: ");
                if (!int.TryParse(cantidadInput, out int cantidad) || cantidad <= 0)
                {
                    _view.MostrarError("Cantidad inválida. Debe ser un número mayor a 0.");
                    return;
                }

                var producto = new Producto(nombre, precio, cantidad);
                _pedidoBuilder.AgregarProducto(producto);

                _view.MostrarExito($"Producto agregado: {producto}");
            }
            catch (Exception ex)
            {
                _view.MostrarError($"Error al agregar producto: {ex.Message}");
            }
        }

        public void ConfigurarDatosCliente()
        {
            try
            {
                var cliente = _view.LeerEntrada("Nombre del cliente: ");
                var direccion = _view.LeerEntrada("Dirección: ");

                _pedidoBuilder.SetCliente(cliente).SetDireccion(direccion);
                _view.MostrarExito("Datos del cliente configurados.");
            }
            catch (Exception ex)
            {
                _view.MostrarError($"Error al configurar datos: {ex.Message}");
            }
        }

        public void SeleccionarEnvio()
        {
            try
            {
                _view.MostrarMensaje("\nSeleccione tipo de envío:");
                for (int i = 0; i < _estrategiasEnvio.Count; i++)
                {
                    _view.MostrarMensaje($"{i + 1}. {_estrategiasEnvio[i].Nombre}");
                }

                var opcionInput = _view.LeerEntrada("Opción: ");
                if (!int.TryParse(opcionInput, out int opcion) || opcion < 1 || opcion > _estrategiasEnvio.Count)
                {
                    _view.MostrarError("Opción inválida.");
                    return;
                }

                var estrategia = _estrategiasEnvio[opcion - 1];
                _pedidoBuilder.SetEstrategiaEnvio(estrategia);
                _view.MostrarExito($"Estrategia de envío seleccionada: {estrategia.Nombre}");
            }
            catch (Exception ex)
            {
                _view.MostrarError($"Error al seleccionar envío: {ex.Message}");
            }
        }

        public void ConfirmarPedido()
        {
            try
            {
                var pedido = _pedidoBuilder.Build();
                _view.MostrarResumenPedido(pedido);

                var confirmar = _view.LeerEntrada("\n¿Confirmar pedido? (s/n): ")?.ToLower();

                if (confirmar == "s")
                {
                    // 1. Disparar notificaciones (Observer)
                    _pedidoService.NotificarObservers(pedido);

                    // 2. Guardar en JSON (Controller)
                    GuardarPedidoEnJson(pedido);

                    // 3. Resetear builder
                    _pedidoBuilder.Reset();

                    _view.MostrarExito("Pedido confirmado y guardado exitosamente!");
                }
                else
                {
                    _view.MostrarMensaje("Pedido cancelado.");
                }
            }
            catch (Exception ex)
            {
                _view.MostrarError($"Error al confirmar pedido: {ex.Message}");
            }
        }

        public void MostrarPedidosGuardados()
        {
            try
            {
                var pedidos = CargarPedidosDelJson();
                _view.MostrarMensaje($"\n--- PEDIDOS GUARDADOS ({pedidos.Count}) ---");

                foreach (var pedido in pedidos)
                {
                    _view.MostrarMensaje($"📦 {pedido.Cliente} - ${pedido.Total} - {pedido.FechaCreacion:g}");
                }
            }
            catch (Exception ex)
            {
                _view.MostrarError($"Error al mostrar pedidos: {ex.Message}");
            }
        }

        // MÉTODOS JSON en el Controller (simple)
        private void GuardarPedidoEnJson(Pedido nuevoPedido)
        {
            var pedidosExistentes = CargarPedidosDelJson();
            pedidosExistentes.Add(nuevoPedido);

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(pedidosExistentes, options);
            File.WriteAllText("pedidos.json", json);
        }

        private List<Pedido> CargarPedidosDelJson()
        {
            if (File.Exists("pedidos.json"))
            {
                try
                {
                    var json = File.ReadAllText("pedidos.json");
                    return JsonSerializer.Deserialize<List<Pedido>>(json) ?? new List<Pedido>();
                }
                catch (Exception ex)
                {
                    _view.MostrarError($"Error al cargar JSON: {ex.Message}");
                }
            }
            return new List<Pedido>();
        }
    }
}