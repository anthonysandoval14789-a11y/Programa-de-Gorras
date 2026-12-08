
using Microsoft.Data.SqlClient;

Console.WriteLine("================================");
Console.WriteLine("   CONTROL DE INVENTARIO");
Console.WriteLine("       TIENDA DE GORRAS");
Console.WriteLine("================================");


ConexionBD conexionBD = new ConexionBD();

try
{
    using (var pruebaConexion = conexionBD.ObtenerConexion())
    {
        pruebaConexion.Open();

        Console.WriteLine("Conexion exitosa con SQL Server.");
    }
}
catch (Exception ex)
{
    Console.WriteLine("Error de conexion: " + ex.Message);
}

Console.WriteLine("\nMARCAS REGISTRADAS EN SQL SERVER");

try
{
    using (SqlConnection conexion = conexionBD.ObtenerConexion())
    {
        conexion.Open();

        string consulta = "SELECT * FROM Marca";

        SqlCommand comando = new SqlCommand(consulta, conexion);

        SqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            Console.WriteLine(lector["Nombre"].ToString());
        }

        lector.Close();
    }
}
catch (Exception ex)
{
    Console.WriteLine("Error al consultar marcas: " + ex.Message);
}


Console.WriteLine("\nCOLORES REGISTRADOS EN SQL SERVER");

try
{
    using (SqlConnection conexion = conexionBD.ObtenerConexion())
    {
        conexion.Open();

        string consulta = "SELECT * FROM Color";

        SqlCommand comando = new SqlCommand(consulta, conexion);

        SqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            Console.WriteLine(lector["Nombre"].ToString());
        }

        lector.Close();
    }
}
catch (Exception ex)
{
    Console.WriteLine("Error al consultar colores: " + ex.Message);
}



int opcion = 0;


List<Gorra> gorras = new List<Gorra>();

List<string> listamarcas = new List<string>();
List<string> listacolores = new List<string>();

listamarcas.Add("Nike");
listamarcas.Add("Adidas");
listamarcas.Add("New era");

listacolores.Add("Negro");
listacolores.Add("Blanco");
listacolores.Add("Azul");

Console.WriteLine("\n--- MARCAS DISPONIBLES ---");

int numeroMarca = 1;

foreach (string marca in listamarcas)
{
    Console.WriteLine(numeroMarca + ". " + marca);
    numeroMarca++;
}

Console.WriteLine("\n--- COLORES DISPONIBLES ---");

int numeroColor = 1;

foreach (string color in listacolores)
{
    Console.WriteLine(numeroColor + ". " + color);
    numeroColor++;
}

do
{
    Console.WriteLine("\n================================");
    Console.WriteLine("       MENU PRINCIPAL");
    Console.WriteLine("================================");
    Console.WriteLine("1. AGREGAR GORRA");
    Console.WriteLine("2. BUSCAR GORRA");
    Console.WriteLine("3. MODIFICAR GORRA");
    Console.WriteLine("4. ELIMINAR GORRA");
    Console.WriteLine("5. LISTAR GORRAS");
    Console.WriteLine("6. MOSTRAR MARCAS");
    Console.WriteLine("7. MOSTRAR COLORES");
    Console.WriteLine("8. BUSCAR GORRAS POR MARCA");
    Console.WriteLine("9. REGISTRAR NUEVA MARCA");
    Console.WriteLine("10. REGISTRAR NUEVO COLOR");
    Console.WriteLine("11. SALIR");

    Console.Write("\nSeleccione una opcion: ");

    int.TryParse(Console.ReadLine(), out opcion);

    switch (opcion)
    {

        case 1:
            {
                try
                {
                    Console.WriteLine("\n--- REGISTRAR NUEVA GORRA ---");

                    int codigo;

                    Console.Write("Ingrese el codigo de la gorra: ");

                    if (!int.TryParse(Console.ReadLine(), out codigo) || codigo <= 0)
                    {
                        Console.WriteLine("Codigo no valido. Debe ingresar un numero mayor que cero.");
                        break;
                    }

                    using (SqlConnection conexion = conexionBD.ObtenerConexion())
                    {
                        conexion.Open();

                        // Check if the cap
                        // code already exists
                        string consultaCodigo = "SELECT COUNT(*) FROM Gorra WHERE Codigo = @Codigo";

                        using (SqlCommand comandoCodigo = new SqlCommand(consultaCodigo, conexion))
                        {
                            comandoCodigo.Parameters.AddWithValue("@Codigo", codigo);

                            int codigoExiste = (int)comandoCodigo.ExecuteScalar();

                            if (codigoExiste > 0)
                            {
                                Console.WriteLine("Este codigo ya existe.");
                                break;
                            }
                        }

                        Console.Write("\nIngrese el nombre de la gorra: ");
                        string nombre = Console.ReadLine() ?? "";
                        nombre = nombre.Trim();

                        if (string.IsNullOrWhiteSpace(nombre))
                        {
                            Console.WriteLine("El nombre de la gorra no puede estar vacio.");
                            break;
                        }

                        Console.WriteLine("\n--- MARCAS DISPONIBLES ---");

                        string consultaMarcas = "SELECT IdMarca, Nombre FROM Marca";

                        using (SqlCommand comandoMarcas = new SqlCommand(consultaMarcas, conexion))
                        using (SqlDataReader lectorMarcas = comandoMarcas.ExecuteReader())
                        {
                            if (!lectorMarcas.HasRows)
                            {
                                Console.WriteLine("No hay marcas registradas.");
                                break;
                            }

                            while (lectorMarcas.Read())
                            {
                                Console.WriteLine(lectorMarcas["IdMarca"] + ". " + lectorMarcas["Nombre"]);
                            }
                        }

                        int idMarca;

                        Console.Write("\nSeleccione el ID de la marca: ");

                        if (!int.TryParse(Console.ReadLine(), out idMarca))
                        {
                            Console.WriteLine("Marca no valida.");
                            break;
                        }

                        string consultaMarca = "SELECT COUNT(*) FROM Marca WHERE IdMarca = @IdMarca";

                        using (SqlCommand comandoMarca = new SqlCommand(consultaMarca, conexion))
                        {
                            comandoMarca.Parameters.AddWithValue("@IdMarca", idMarca);

                            if ((int)comandoMarca.ExecuteScalar() == 0)
                            {
                                Console.WriteLine("La marca seleccionada no existe.");
                                break;
                            }
                        }

                        Console.WriteLine("\n--- COLORES DISPONIBLES ---");

                        string consultaColores = "SELECT IdColor, Nombre FROM Color";

                        using (SqlCommand comandoColores = new SqlCommand(consultaColores, conexion))
                        using (SqlDataReader lectorColores = comandoColores.ExecuteReader())
                        {
                            if (!lectorColores.HasRows)
                            {
                                Console.WriteLine("No hay colores registrados.");
                                break;
                            }

                            while (lectorColores.Read())
                            {
                                Console.WriteLine(lectorColores["IdColor"] + ". " + lectorColores["Nombre"]);
                            }
                        }

                        int idColor;

                        Console.Write("\nSeleccione el ID del color: ");

                        if (!int.TryParse(Console.ReadLine(), out idColor))
                        {
                            Console.WriteLine("Color no valido.");
                            break;
                        }

                        string consultaColor = "SELECT COUNT(*) FROM Color WHERE IdColor = @IdColor";

                        using (SqlCommand comandoColor = new SqlCommand(consultaColor, conexion))
                        {
                            comandoColor.Parameters.AddWithValue("@IdColor", idColor);

                            if ((int)comandoColor.ExecuteScalar() == 0)
                            {
                                Console.WriteLine("El color seleccionado no existe.");
                                break;
                            }
                        }

                        decimal precio;

                        Console.Write("\nIngrese el precio: ");

                        if (!decimal.TryParse(Console.ReadLine(), out precio) || precio <= 0)
                        {
                            Console.WriteLine("Precio no valido. Debe ingresar un numero mayor que cero.");
                            break;
                        }

                        int cantidad;

                        Console.Write("\nIngrese la cantidad disponible: ");

                        if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 0)
                        {
                            Console.WriteLine("Cantidad no valida. No puede ser negativa.");
                            break;
                        }

                       
                        string insertar = @"INSERT INTO Gorra
                    (Codigo, Nombre, IdMarca, IdColor, Precio, Cantidad)
                    VALUES
                    (@Codigo, @Nombre, @IdMarca, @IdColor, @Precio, @Cantidad)";

                        using (SqlCommand comandoGorra = new SqlCommand(insertar, conexion))
                        {
                            comandoGorra.Parameters.AddWithValue("@Codigo", codigo);
                            comandoGorra.Parameters.AddWithValue("@Nombre", nombre);
                            comandoGorra.Parameters.AddWithValue("@IdMarca", idMarca);
                            comandoGorra.Parameters.AddWithValue("@IdColor", idColor);
                            comandoGorra.Parameters.AddWithValue("@Precio", precio);
                            comandoGorra.Parameters.AddWithValue("@Cantidad", cantidad);

                            int filas = comandoGorra.ExecuteNonQuery();

                            if (filas > 0)
                            {
                                Console.WriteLine("\n¡Gorra registrada correctamente!");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ocurrio un error al registrar la gorra: " + ex.Message);
                }

                break;
            }


        case 2:
            {
                try
                {
                    Console.WriteLine("\n--- BUSCAR GORRA ---");

                    int codigoBuscar;

                    Console.Write("Ingrese el codigo de la gorra: ");

                    if (!int.TryParse(Console.ReadLine(), out codigoBuscar) || codigoBuscar <= 0)
                    {
                        Console.WriteLine("Codigo no valido.");
                        break;
                    }

                    using (SqlConnection conexion = conexionBD.ObtenerConexion())
                    {
                        conexion.Open();

                        string consulta = @"SELECT 
                                    G.Codigo,
                                    G.Nombre,
                                    M.Nombre AS Marca,
                                    C.Nombre AS Color,
                                    G.Precio,
                                    G.Cantidad
                                    FROM Gorra G
                                    INNER JOIN Marca M ON G.IdMarca = M.IdMarca
                                    INNER JOIN Color C ON G.IdColor = C.IdColor
                                    WHERE G.Codigo = @Codigo";

                        SqlCommand comando = new SqlCommand(consulta, conexion);

                        comando.Parameters.AddWithValue("@Codigo", codigoBuscar);

                        SqlDataReader lector = comando.ExecuteReader();

                        if (lector.Read())
                        {
                            Console.WriteLine("\nGORRA ENCONTRADA");

                            Console.WriteLine("Codigo: " + lector["Codigo"]);
                            Console.WriteLine("Nombre: " + lector["Nombre"]);
                            Console.WriteLine("Marca: " + lector["Marca"]);
                            Console.WriteLine("Color: " + lector["Color"]);
                            Console.WriteLine("Precio: " + lector["Precio"]);
                            Console.WriteLine("Cantidad: " + lector["Cantidad"]);
                        }
                        else
                        {
                            Console.WriteLine("No se encontro una gorra con ese codigo.");
                        }

                        lector.Close();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ocurrio un error al buscar la gorra: " + ex.Message);
                }

                break;
            }


        case 3:
            {
                try
                {
                    Console.WriteLine("\n--- MODIFICAR GORRA ---");

                    int codigoModificar;

                    Console.Write("Ingrese el codigo de la gorra: ");

                    if (!int.TryParse(Console.ReadLine(), out codigoModificar) || codigoModificar <= 0)
                    {
                        Console.WriteLine("Codigo no valido.");
                        break;
                    }

                    using (SqlConnection conexion = conexionBD.ObtenerConexion())
                    {
                        conexion.Open();

                        // Check if the cap exists in the database
                        string consultaBuscar = "SELECT Codigo FROM Gorra WHERE Codigo = @Codigo";

                        using (SqlCommand comandoBuscar = new SqlCommand(consultaBuscar, conexion))
                        {
                            comandoBuscar.Parameters.AddWithValue("@Codigo", codigoModificar);

                            object resultado = comandoBuscar.ExecuteScalar();

                            if (resultado == null || resultado == DBNull.Value)
                            {
                                Console.WriteLine("No se encontro una gorra con ese codigo.");
                                break;
                            }
                        }

                        Console.WriteLine("\nGORRA ENCONTRADA");

                        Console.Write("\nIngrese el nuevo nombre de la gorra: ");
                        string nombreNuevo = Console.ReadLine() ?? "";
                        nombreNuevo = nombreNuevo.Trim();

                        if (string.IsNullOrWhiteSpace(nombreNuevo))
                        {
                            Console.WriteLine("El nombre no puede estar vacio.");
                            break;
                        }

                        Console.WriteLine("\n--- MARCAS DISPONIBLES ---");

                        string consultaMarcas = "SELECT IdMarca, Nombre FROM Marca";

                        using (SqlCommand comandoMarcas = new SqlCommand(consultaMarcas, conexion))
                        using (SqlDataReader lectorMarcas = comandoMarcas.ExecuteReader())
                        {
                            if (!lectorMarcas.HasRows)
                            {
                                Console.WriteLine("No hay marcas registradas.");
                                break;
                            }

                            while (lectorMarcas.Read())
                            {
                                Console.WriteLine(lectorMarcas["IdMarca"] + ". " + lectorMarcas["Nombre"]);
                            }
                        }

                        int idMarca;

                        Console.Write("\nSeleccione la nueva marca: ");

                        if (!int.TryParse(Console.ReadLine(), out idMarca))
                        {
                            Console.WriteLine("La marca seleccionada no es valida.");
                            break;
                        }

                        string consultaMarca = "SELECT COUNT(*) FROM Marca WHERE IdMarca = @IdMarca";

                        using (SqlCommand comandoMarca = new SqlCommand(consultaMarca, conexion))
                        {
                            comandoMarca.Parameters.AddWithValue("@IdMarca", idMarca);

                            if ((int)comandoMarca.ExecuteScalar() == 0)
                            {
                                Console.WriteLine("La marca seleccionada no existe.");
                                break;
                            }
                        }

                        Console.WriteLine("\n--- COLORES DISPONIBLES ---");

                        string consultaColores = "SELECT IdColor, Nombre FROM Color";

                        using (SqlCommand comandoColores = new SqlCommand(consultaColores, conexion))
                        using (SqlDataReader lectorColores = comandoColores.ExecuteReader())
                        {
                            if (!lectorColores.HasRows)
                            {
                                Console.WriteLine("No hay colores registrados.");
                                break;
                            }

                            while (lectorColores.Read())
                            {
                                Console.WriteLine(lectorColores["IdColor"] + ". " + lectorColores["Nombre"]);
                            }
                        }

                        int idColor;

                        Console.Write("\nSeleccione el nuevo color: ");

                        if (!int.TryParse(Console.ReadLine(), out idColor))
                        {
                            Console.WriteLine("El color seleccionado no es valido.");
                            break;
                        }

                        string consultaColor = "SELECT COUNT(*) FROM Color WHERE IdColor = @IdColor";

                        using (SqlCommand comandoColor = new SqlCommand(consultaColor, conexion))
                        {
                            comandoColor.Parameters.AddWithValue("@IdColor", idColor);

                            if ((int)comandoColor.ExecuteScalar() == 0)
                            {
                                Console.WriteLine("El color seleccionado no existe.");
                                break;
                            }
                        }

                        decimal precioNuevo;

                        Console.Write("\nIngrese el nuevo precio: ");

                        if (!decimal.TryParse(Console.ReadLine(), out precioNuevo) || precioNuevo <= 0)
                        {
                            Console.WriteLine("Precio no valido. Debe ingresar un numero mayor que cero.");
                            break;
                        }

                        int cantidadNueva;

                        Console.Write("\nIngrese la nueva cantidad: ");

                        if (!int.TryParse(Console.ReadLine(), out cantidadNueva) || cantidadNueva < 0)
                        {
                            Console.WriteLine("Cantidad no valida. No puede ser negativa.");
                            break;
                        }

                        // Update the cap information in our database
                        string consultaActualizar = @"UPDATE Gorra SET
                         Nombre = @Nombre,
                         IdMarca = @IdMarca,
                         IdColor = @IdColor,
                         Precio = @Precio,
                         Cantidad = @Cantidad
                         WHERE Codigo = @Codigo";

                        using (SqlCommand comandoActualizar = new SqlCommand(consultaActualizar, conexion))
                        {
                            comandoActualizar.Parameters.AddWithValue("@Nombre", nombreNuevo);
                            comandoActualizar.Parameters.AddWithValue("@IdMarca", idMarca);
                            comandoActualizar.Parameters.AddWithValue("@IdColor", idColor);
                            comandoActualizar.Parameters.AddWithValue("@Precio", precioNuevo);
                            comandoActualizar.Parameters.AddWithValue("@Cantidad", cantidadNueva);
                            comandoActualizar.Parameters.AddWithValue("@Codigo", codigoModificar);

                            int filas = comandoActualizar.ExecuteNonQuery();

                            if (filas > 0)
                            {
                                Console.WriteLine("\n¡Gorra modificada correctamente!");
                            }
                            else
                            {
                                Console.WriteLine("No se pudieron modificar los datos.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ocurrio un error al modificar la gorra: " + ex.Message);
                }

                break;
            }




        case 4:
            {
                try
                {
                    Console.WriteLine("\n--- ELIMINAR GORRA ---");

                    int codigoEliminar;

                    Console.Write("Ingrese el codigo de la gorra: ");

                    if (!int.TryParse(Console.ReadLine(), out codigoEliminar) || codigoEliminar <= 0)
                    {
                        Console.WriteLine("Codigo no valido.");
                        break;
                    }

                    using (SqlConnection conexion = conexionBD.ObtenerConexion())
                    {
                        conexion.Open();

                        // Check if the cap exists in the database
                        string consultaBuscar = "SELECT Codigo FROM Gorra WHERE Codigo = @Codigo";

                        using (SqlCommand comandoBuscar = new SqlCommand(consultaBuscar, conexion))
                        {
                            comandoBuscar.Parameters.AddWithValue("@Codigo", codigoEliminar);

                            object resultado = comandoBuscar.ExecuteScalar();

                            if (resultado == null || resultado == DBNull.Value)
                            {
                                Console.WriteLine("No se encontro una gorra con ese codigo.");
                                break;
                            }
                        }

                        Console.WriteLine("\nGORRA ENCONTRADA");

                        string consultaEliminar = "DELETE FROM Gorra WHERE Codigo = @Codigo";

                        using (SqlCommand comandoEliminar = new SqlCommand(consultaEliminar, conexion))
                        {
                            comandoEliminar.Parameters.AddWithValue("@Codigo", codigoEliminar);

                            int filas = comandoEliminar.ExecuteNonQuery();

                            if (filas > 0)
                            {
                                Console.WriteLine("La gorra fue eliminada correctamente.");
                            }
                            else
                            {
                                Console.WriteLine("No se pudo eliminar la gorra.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ocurrio un error al eliminar la gorra: " + ex.Message);
                }

                break;
            }



        case 5:
            {
                try
                {
                    Console.WriteLine("\n--- LISTAR GORRAS ---");

                    using (SqlConnection conexion = conexionBD.ObtenerConexion())
                    {
                        conexion.Open();

                        // Get all caps from SQL Server
                        string consulta = @"SELECT
                                    G.Codigo,
                                    G.Nombre,
                                    M.Nombre AS Marca,
                                    C.Nombre AS Color,
                                    G.Precio,
                                    G.Cantidad
                                    FROM Gorra G
                                    INNER JOIN Marca M ON G.IdMarca = M.IdMarca
                                    INNER JOIN Color C ON G.IdColor = C.IdColor";

                        SqlCommand comando = new SqlCommand(consulta, conexion);

                        SqlDataReader lector = comando.ExecuteReader();

                        if (!lector.HasRows)
                        {
                            Console.WriteLine("No hay gorras registradas en el inventario.");
                        }
                        else
                        {
                            while (lector.Read())
                            {
                                Console.WriteLine("\n------------------------");
                                Console.WriteLine("Codigo: " + lector["Codigo"]);
                                Console.WriteLine("Nombre: " + lector["Nombre"]);
                                Console.WriteLine("Marca: " + lector["Marca"]);
                                Console.WriteLine("Color: " + lector["Color"]);
                                Console.WriteLine("Precio: " + lector["Precio"]);
                                Console.WriteLine("Cantidad: " + lector["Cantidad"]);
                                Console.WriteLine("------------------------");
                            }
                        }

                        lector.Close();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ocurrio un error al listar las gorras: " + ex.Message);
                }

                break;
            }

        case 6:
            {
                try
                {
                    Console.WriteLine("\n--- MOSTRAR MARCAS ---");

                    using (SqlConnection conexion = conexionBD.ObtenerConexion())
                    {
                        // Connect to SQL Server and open
                        // the database connection
                        conexion.Open();


                        string consulta = "SELECT Nombre FROM Marca";

                        SqlCommand comando = new SqlCommand(consulta, conexion);

                        SqlDataReader lector = comando.ExecuteReader();

                        int contador = 1;

                        // Check if there are any brands
                        // registered in the database
                        if (!lector.HasRows)
                        {
                            Console.WriteLine("No hay marcas registradas.");
                        }
                        else
                        {
                            
                            while (lector.Read())
                            {
                                Console.WriteLine(contador + ". " + lector["Nombre"]);
                                contador++;
                            }
                        }

                        lector.Close();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ocurrio un error al mostrar las marcas: " + ex.Message);
                }

                break;
            }

        case 7:
            {
                Console.WriteLine("\n--- MOSTRAR COLORES ---");

                try
                {
                    // Connect to SQL Server and
                    // open the database connection
                    using (SqlConnection conexion = conexionBD.ObtenerConexion())
                    {
                        conexion.Open();

                        string consulta = "SELECT Nombre FROM Color";

                        using (SqlCommand comando = new SqlCommand(consulta, conexion))
                        using (SqlDataReader lector = comando.ExecuteReader())
                        {
                            
                            if (!lector.HasRows)
                            {
                                Console.WriteLine("No hay colores registrados.");
                            }
                            else
                            {
                                int contador = 1;

                                while (lector.Read())
                                {
                                    Console.WriteLine(contador + ". " + lector["Nombre"].ToString());
                                    contador++;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al mostrar los colores: " + ex.Message);
                }

                break;
            }



        case 8:
            {
                Console.WriteLine("\n--- BUSCAR GORRAS POR MARCA ---");

                try
                {
                    using (SqlConnection conexion = conexionBD.ObtenerConexion())
                    {
                        conexion.Open();

                        // Show the brands registered in our database
                        string consultaMarcas = "SELECT IdMarca, Nombre FROM Marca";

                        using (SqlCommand comandoMarcas = new SqlCommand(consultaMarcas, conexion))
                        using (SqlDataReader lectorMarcas = comandoMarcas.ExecuteReader())
                        {
                            if (!lectorMarcas.HasRows)
                            {
                                Console.WriteLine("No hay marcas registradas.");
                                break;
                            }

                            Console.WriteLine("\n--- MARCAS DISPONIBLES ---");

                            while (lectorMarcas.Read())
                            {
                                Console.WriteLine(
                                    lectorMarcas["IdMarca"] + ". " +
                                    lectorMarcas["Nombre"]);
                            }
                        }

                        int seleccionMarcaBuscar;

                        Console.Write("\nSeleccione el ID de la marca: ");

                        if (!int.TryParse(Console.ReadLine(), out seleccionMarcaBuscar))
                        {
                            Console.WriteLine("Seleccion no valida.");
                            break;
                        }

                        // Find all caps that belong to the selected brand
                        string consulta = @"
                    SELECT G.Codigo, G.Nombre, M.Nombre AS Marca,
                           C.Nombre AS Color, G.Precio, G.Cantidad
                    FROM Gorra G
                    INNER JOIN Marca M ON G.IdMarca = M.IdMarca
                    INNER JOIN Color C ON G.IdColor = C.IdColor
                    WHERE G.IdMarca = @IdMarca";

                        using (SqlCommand comando = new SqlCommand(consulta, conexion))
                        {
                            comando.Parameters.AddWithValue("@IdMarca", seleccionMarcaBuscar);

                            using (SqlDataReader lector = comando.ExecuteReader())
                            {
                                if (!lector.HasRows)
                                {
                                    Console.WriteLine("No hay gorras registradas de esta marca.");
                                }
                                else
                                {
                                    while (lector.Read())
                                    {
                                        Console.WriteLine("\n------------------------");
                                        Console.WriteLine("Codigo: " + lector["Codigo"]);
                                        Console.WriteLine("Nombre: " + lector["Nombre"]);
                                        Console.WriteLine("Marca: " + lector["Marca"]);
                                        Console.WriteLine("Color: " + lector["Color"]);
                                        Console.WriteLine("Precio: " + lector["Precio"]);
                                        Console.WriteLine("Cantidad: " + lector["Cantidad"]);
                                        Console.WriteLine("------------------------");
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al buscar gorras: " + ex.Message);
                }

                break;
            }




        case 9:
            {
                Console.WriteLine("\n--- REGISTRAR NUEVA MARCA ---");

                Console.Write("Ingrese el nombre de la nueva marca: ");
                string nuevaMarca = Console.ReadLine() ?? "";

                nuevaMarca = nuevaMarca.Trim();

                if (string.IsNullOrWhiteSpace(nuevaMarca))
                {
                    Console.WriteLine("El nombre de la marca no puede estar vacio.");
                }
                else
                {
                    try
                    {
                        using (SqlConnection conexion = conexionBD.ObtenerConexion())
                        {
                            conexion.Open();

                            // Check if the brand already exists in the database
                            string consulta = "SELECT COUNT(*) FROM Marca WHERE LOWER(Nombre) = LOWER(@Nombre)";

                            using (SqlCommand comando = new SqlCommand(consulta, conexion))
                            {
                                comando.Parameters.AddWithValue("@Nombre", nuevaMarca);

                                int marcaExiste = (int)comando.ExecuteScalar();

                                if (marcaExiste > 0)
                                {
                                    Console.WriteLine("Esta marca ya existe.");
                                }
                                else
                                {
                                    // Save the new brand in our database
                                    string insertar = "INSERT INTO Marca (Nombre) VALUES (@Nombre)";

                                    using (SqlCommand comandoInsertar = new SqlCommand(insertar, conexion))
                                    {
                                        comandoInsertar.Parameters.AddWithValue("@Nombre", nuevaMarca);
                                        comandoInsertar.ExecuteNonQuery();
                                    }

                                    Console.WriteLine("La marca fue registrada correctamente.");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error al registrar la marca: " + ex.Message);
                    }
                }

                break;
            }



        case 10:
            {
                Console.WriteLine("\n--- REGISTRAR NUEVO COLOR ---");

                Console.Write("Ingrese el nombre del nuevo color: ");
                string nuevoColor = Console.ReadLine() ?? "";

                nuevoColor = nuevoColor.Trim();

                if (string.IsNullOrWhiteSpace(nuevoColor))
                {
                    Console.WriteLine("El nombre del color no puede estar vacio.");
                }
                else
                {
                    try
                    {
                        using (SqlConnection conexion = conexionBD.ObtenerConexion())
                        {
                            conexion.Open();

                            //CHECK IF THE COLOR ALREADY, EXIXTS IN THE DATA BASE 
                            string consulta = "SELECT COUNT(*) FROM Color WHERE LOWER(Nombre) = LOWER(@Nombre)";

                            using (SqlCommand comando = new SqlCommand(consulta, conexion))
                            {
                                comando.Parameters.AddWithValue("@Nombre", nuevoColor);

                                int colorExiste = (int)comando.ExecuteScalar();

                                if (colorExiste > 0)
                                {
                                    Console.WriteLine("Este color ya existe.");
                                }
                                else
                                {
                                    /// HERE SAVE NEW CODE IN DATE BASE 
                                    string insertar = "INSERT INTO Color (Nombre) VALUES (@Nombre)";

                                    using (SqlCommand comandoInsertar = new SqlCommand(insertar, conexion))
                                    {
                                        comandoInsertar.Parameters.AddWithValue("@Nombre", nuevoColor);
                                        comandoInsertar.ExecuteNonQuery();
                                    }

                                    Console.WriteLine("El color fue registrado correctamente.");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error al registrar el color: " + ex.Message);
                    }
                }

                break;
            }


        case 11:
            {
                Console.WriteLine("\nGracias por utilizar el sistema de inventario.");
                break;
            }

        default:
            Console.WriteLine("Opcion no valida");
            break;
    }

} while (opcion != 11);
