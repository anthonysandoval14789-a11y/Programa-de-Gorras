
using Microsoft.Data.SqlClient;

namespace InventarioGorrasWindowsForms.Datos
{
    public class ConexionBD
    {
        
        private string cadenaConexion = "Server=localhost;Database=InventarioGorrasBD;Integrated Security=True;TrustServerCertificate=True;";

        
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
