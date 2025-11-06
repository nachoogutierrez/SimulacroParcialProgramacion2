namespace SegundoParicalSimulacro.Models
{
    public class Producto
    {
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }

        public Producto(string nombre, decimal precio, int cantidad)
        {
            Nombre = nombre;
            Precio = precio;
            Cantidad = cantidad;
        }

        public decimal GetSubtotal()
        {
            return Precio * Cantidad;
        }

        public override string ToString()
        {
            return $"{Nombre} - ${Precio} x {Cantidad} = ${GetSubtotal()}";
        }
    }
}
