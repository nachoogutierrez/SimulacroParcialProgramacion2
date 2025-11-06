using SegundoParicalSimulacro.Interfaces;
using System;

namespace SegundoParicalSimulacro.Services.Strategies
{
    public class MotoEnvioStrategy : IEnvioStrategy
    {
        public string Nombre => "Envío en Moto";

        public decimal CalcularCosto(decimal subtotal)
        {
            return Math.Max(5, subtotal * 0.05m);
        }
    }

    public class CorreoEnvioStrategy : IEnvioStrategy
    {
        public string Nombre => "Envío por Correo";

        public decimal CalcularCosto(decimal subtotal)
        {
            return Math.Max(3, subtotal * 0.03m);
        }
    }

    public class RetiroEnvioStrategy : IEnvioStrategy
    {
        public string Nombre => "Retiro en Local";

        public decimal CalcularCosto(decimal subtotal)
        {
            return 0;
        }
    }
}