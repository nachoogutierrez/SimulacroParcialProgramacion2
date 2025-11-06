using System.Collections.Generic;

namespace SegundoParicalSimulacro.Interfaces
{
    public interface IRepositorio<T>
    {
        void Guardar(T entidad);
        List<T> ObtenerTodos();
    }
}
