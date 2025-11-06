namespace SegundoParicalSimulacro.Interfaces
{
    public interface IEnvioStrategy
    {
        string Nombre { get; }
        decimal CalcularCosto(decimal subtotal);
    }
}
