using SegundoParicalSimulacro.Interfaces;
using SegundoParicalSimulacro.Models;
using System;
using System.Collections.Generic;

namespace SegundoParicalSimulacro.Services
{
    public class PedidoService
    {
        private readonly List<IPedidoObserver> _observers = new List<IPedidoObserver>();

        public void AgregarObserver(IPedidoObserver observer)
        {
            _observers.Add(observer);
        }

        public void RemoverObserver(IPedidoObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotificarObservers(Pedido pedido)
        {
            try
            {
                // Validaciones simples
                if (pedido.Productos.Count == 0)
                    throw new InvalidOperationException("El pedido debe tener al menos un producto");

                if (string.IsNullOrEmpty(pedido.Cliente))
                    throw new InvalidOperationException("El cliente es requerido");

                // Notificar a todos los observadores
                foreach (var observer in _observers)
                {
                    observer.Actualizar(pedido);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al notificar pedido: {ex.Message}");
            }
        }
    }
}