using SegundoParicalSimulacro.Interfaces;
using SegundoParicalSimulacro.Models;
using System.Collections.Generic;
using System.Text.Json;
namespace SegundoParicalSimulacro.Repository
{
    public class RepositorioJson : IRepositorio<Pedido>
    {
        public void Guardar(Pedido pedido)
        {
            // Vacío - todo se maneja desde el Controller
        }

        public List<Pedido> ObtenerTodos()
        {
            // Vacío - todo se maneja desde el Controller
            return new List<Pedido>();
        }
    }
}