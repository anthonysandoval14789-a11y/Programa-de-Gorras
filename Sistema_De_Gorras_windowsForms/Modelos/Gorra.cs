
namespace InventarioGorrasWindowsForms.Modelos
{
    public class Gorra
    {
        public int Codigo { get; private set; }
        public string Nombre { get; private set; }
        public Marca Marca { get; private set; }
        public Color Color { get; private set; }
        public decimal Precio { get; private set; }
        public int Cantidad { get; private set; }

        public Gorra(int codigo, string nombre, Marca marca, Color color, decimal precio, int cantidad)
        {
            Codigo = codigo;
            Nombre = nombre;
            Marca = marca;
            Color = color;
            Precio = precio;
            Cantidad = cantidad;
        }

        public void CambiarNombre(string nuevoNombre)
        {
            if (!string.IsNullOrWhiteSpace(nuevoNombre))
            {
                Nombre = nuevoNombre;
            }
        }

        public void CambiarPrecio(decimal nuevoPrecio)
        {
            if (nuevoPrecio > 0)
            {
                Precio = nuevoPrecio;
            }
        }

        public void CambiarCantidad(int nuevaCantidad)
        {
            if (nuevaCantidad >= 0)
            {
                Cantidad = nuevaCantidad;
            }
        }

        public void CambiarMarca(Marca nuevaMarca)
        {
            if (nuevaMarca != null)
            {
                Marca = nuevaMarca;
            }
        }

        public void CambiarColor(Color nuevoColor)
        {
            if (nuevoColor != null)
            {
                Color = nuevoColor;
            }
        }
    }
}
