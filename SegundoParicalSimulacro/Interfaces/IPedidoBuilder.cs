using SegundoParicalSimulacro.Models;

namespace SegundoParicalSimulacro.Interfaces
{
    public interface IPedidoBuilder
    {
        IPedidoBuilder AgregarProducto(Producto producto);
        IPedidoBuilder SetCliente(string cliente);
        IPedidoBuilder SetDireccion(string direccion);
        IPedidoBuilder SetEstrategiaEnvio(IEnvioStrategy estrategia);
        Pedido Build();
        void Reset();
    }
}