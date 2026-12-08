
namespace InventarioGorrasWindowsForms.Modelos
{
    public class Color
    {
        public string Nombre { get; private set; }

        public Color(string nombre)
        {
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                Nombre = nombre;
            }
        }

        public void CambiarNombre(string nuevoNombre)
        {
            if (!string.IsNullOrWhiteSpace(nuevoNombre))
            {
                Nombre = nuevoNombre;
            }
        }
    }
}
