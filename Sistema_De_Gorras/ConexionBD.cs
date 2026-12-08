using Microsoft.Data.SqlClient;

public class ConexionBD
{
    private string cadenaConexion = "Server=localhost;Database=InventarioGorrasBD;Integrated Security=True;TrustServerCertificate=True;";

    public SqlConnection ObtenerConexion()
    {
        SqlConnection conexion = new SqlConnection(cadenaConexion);

        return conexion;
    }
}