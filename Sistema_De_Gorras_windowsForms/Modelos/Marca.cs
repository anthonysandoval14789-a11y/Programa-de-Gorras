
namespace InventarioGorrasWindowsForms.Modelos
{
    public class Marca
    {
        public string Nombre { get; private set; }

        public Marca(string nombre)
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
