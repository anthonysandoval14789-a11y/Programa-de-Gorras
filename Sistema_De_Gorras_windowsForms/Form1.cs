
using Microsoft.Data.SqlClient;
using InventarioGorrasWindowsForms.Datos;
using System.Data;
using System.Drawing;

namespace InventarioGorrasWindowsForms
{
    public partial class Form1 : Form
    {
        ConexionBD conexionBD = new ConexionBD();

        public Form1()
        {
            InitializeComponent();
            MostrarInicio();
        }

        // Opens a connection to SQL Server.
        private SqlConnection ObtenerConexionAbierta()
        {
            SqlConnection conexion = conexionBD.ObtenerConexion();
            conexion.Open();
            return conexion;
        }

        // Executes a query that returns one number.
        private int ObtenerTotal(string consulta)
        {
            try
            {
                using (SqlConnection conexion = ObtenerConexionAbierta())
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al consultar los datos: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return 0;
            }
        }

        // Gets information from the database in table format.
        private DataTable ObtenerDatos(string consulta)
        {
            DataTable tabla = new DataTable();

            try
            {
                using (SqlConnection conexion = ObtenerConexionAbierta())
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    tabla.Load(lector);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los datos: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            return tabla;
        }

        private void LimpiarPanel()
        {
            panelPrincipal.Controls.Clear();
        }

        // Displays the main dashboard with real database information.
        private void MostrarInicio()
        {
            LimpiarPanel();

            panelPrincipal.Location = new Point(620, 15);
            panelPrincipal.Size = new Size(630, 420);
            panelPrincipal.BackColor = Color.White;

            int totalGorras = ObtenerTotal(
                "SELECT COUNT(*) FROM Gorra");

            int totalMarcas = ObtenerTotal(
                "SELECT COUNT(*) FROM Marca");

            int totalColores = ObtenerTotal(
                "SELECT COUNT(*) FROM Color");

            int pocoInventario = ObtenerTotal(
                "SELECT COUNT(*) FROM Gorra WHERE Cantidad <= 5");

            Label titulo = new Label();
            titulo.Text = "PANEL DE CONTROL";
            titulo.Font = new Font("Arial", 18, FontStyle.Bold);
            titulo.ForeColor = Color.MidnightBlue;
            titulo.Location = new Point(20, 15);
            titulo.AutoSize = true;

            Label bienvenida = new Label();
            bienvenida.Text = "Bienvenido al sistema de inventario de gorras";
            bienvenida.Font = new Font("Arial", 10);
            bienvenida.ForeColor = Color.Gray;
            bienvenida.Location = new Point(22, 50);
            bienvenida.AutoSize = true;

            panelPrincipal.Controls.Add(titulo);
            panelPrincipal.Controls.Add(bienvenida);

            panelPrincipal.Controls.Add(CrearTarjeta(
                "TOTAL DE GORRAS", totalGorras.ToString(),
                "Productos registrados", 20, 95));

            panelPrincipal.Controls.Add(CrearTarjeta(
                "MARCAS", totalMarcas.ToString(),
                "Marcas registradas", 325, 95));

            panelPrincipal.Controls.Add(CrearTarjeta(
                "COLORES", totalColores.ToString(),
                "Colores registrados", 20, 235));

            panelPrincipal.Controls.Add(CrearTarjeta(
                "POCO INVENTARIO", pocoInventario.ToString(),
                "Productos por revisar", 325, 235));

            panelPrincipal.BringToFront();
        }

        // Creates each dashboard card.
        private Panel CrearTarjeta(
            string titulo, string valor,
            string descripcion, int x, int y)
        {
            Panel tarjeta = new Panel();

            tarjeta.BackColor = Color.WhiteSmoke;
            tarjeta.Location = new Point(x, y);
            tarjeta.Size = new Size(275, 115);
            tarjeta.BorderStyle = BorderStyle.FixedSingle;

            Label lblTitulo = new Label();
            lblTitulo.Text = titulo;
            lblTitulo.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTitulo.ForeColor = Color.MidnightBlue;
            lblTitulo.Location = new Point(15, 12);
            lblTitulo.AutoSize = true;

            Label lblValor = new Label();
            lblValor.Text = valor;
            lblValor.Font = new Font("Arial", 25, FontStyle.Bold);
            lblValor.ForeColor = Color.MidnightBlue;
            lblValor.Location = new Point(15, 35);
            lblValor.AutoSize = true;

            Label lblDescripcion = new Label();
            lblDescripcion.Text = descripcion;
            lblDescripcion.Font = new Font("Arial", 9);
            lblDescripcion.ForeColor = Color.Gray;
            lblDescripcion.Location = new Point(17, 85);
            lblDescripcion.AutoSize = true;

            tarjeta.Controls.Add(lblTitulo);
            tarjeta.Controls.Add(lblValor);
            tarjeta.Controls.Add(lblDescripcion);

            return tarjeta;
        }

        // Prepares the panel for each section.
        private void PrepararSeccion(string titulo)
        {
            LimpiarPanel();

            lblEncabezado.Text = titulo;
            lblEncabezado.Font = new Font("Arial", 14, FontStyle.Bold);
            lblEncabezado.Location = new Point(20, 15);
            lblEncabezado.AutoSize = true;

            panelPrincipal.Controls.Add(lblEncabezado);
            panelPrincipal.BringToFront();
        }

        // Creates a text field with its label.
        private TextBox CrearCampo(
            string texto, int x, int y, int ancho = 180)
        {
            Label etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.Location = new Point(x, y + 3);
            etiqueta.AutoSize = true;

            TextBox campo = new TextBox();
            campo.Location = new Point(x + 110, y);
            campo.Width = ancho;

            panelPrincipal.Controls.Add(etiqueta);
            panelPrincipal.Controls.Add(campo);

            return campo;
        }

        // Creates a dropdown connected to a database table.
        private ComboBox CrearCombo(
            string consulta, int x, int y)
        {
            ComboBox combo = new ComboBox();

            combo.Location = new Point(x + 110, y);
            combo.Width = 180;
            combo.DropDownStyle = ComboBoxStyle.DropDownList;

            DataTable datos = ObtenerDatos(consulta);

            combo.DataSource = datos;
            combo.DisplayMember = "Nombre";

            if (consulta.Contains("Marca"))
                combo.ValueMember = "IdMarca";
            else
                combo.ValueMember = "IdColor";

            if (datos.Rows.Count == 0)
                combo.SelectedIndex = -1;

            panelPrincipal.Controls.Add(combo);

            return combo;
        }

        // Creates a button for the different sections.
        private Button CrearBoton(
            string texto, int x, int y, int ancho = 180)
        {
            Button boton = new Button();

            boton.Text = texto;
            boton.Location = new Point(x, y);
            boton.Width = ancho;
            boton.Height = 35;

            panelPrincipal.Controls.Add(boton);

            return boton;
        }

        // Loads brands into a dropdown.
        private void CargarMarcas(ComboBox combo)
        {
            DataTable datos = ObtenerDatos(
                "SELECT IdMarca, Nombre FROM Marca ORDER BY Nombre");

            combo.DataSource = datos;
            combo.DisplayMember = "Nombre";
            combo.ValueMember = "IdMarca";
        }

        // Loads colors into a dropdown.
        private void CargarColores(ComboBox combo)
        {
            DataTable datos = ObtenerDatos(
                "SELECT IdColor, Nombre FROM Color ORDER BY Nombre");

            combo.DataSource = datos;
            combo.DisplayMember = "Nombre";
            combo.ValueMember = "IdColor";
        }

        // Checks the information entered for a cap.
        private bool ValidarGorra(
            string codigoTexto,
            string nombre,
            string precioTexto,
            string cantidadTexto,
            ComboBox marca,
            ComboBox color,
            out int codigo,
            out decimal precio,
            out int cantidad)
        {
            codigo = 0;
            precio = 0;
            cantidad = 0;

            if (!int.TryParse(codigoTexto, out codigo) || codigo <= 0)
            {
                MessageBox.Show("El código debe ser un número mayor que cero.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Debe escribir el nombre de la gorra.");
                return false;
            }

            if (marca.SelectedValue == null ||
                color.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar una marca y un color.");
                return false;
            }

            if (!decimal.TryParse(precioTexto, out precio) || precio <= 0)
            {
                MessageBox.Show("El precio debe ser mayor que cero.");
                return false;
            }

            if (!int.TryParse(cantidadTexto, out cantidad) || cantidad < 0)
            {
                MessageBox.Show("La cantidad no puede ser negativa.");
                return false;
            }

            return true;
        }

        // Registers a new cap.
        private void MostrarRegistro()
        {
            PrepararSeccion("REGISTRAR GORRA");

            TextBox txtCodigo = CrearCampo("Código:", 20, 55);
            TextBox txtNombre = CrearCampo("Nombre:", 20, 95);

            Label lblMarca = new Label();
            lblMarca.Text = "Marca:";
            lblMarca.Location = new Point(20, 135);
            lblMarca.AutoSize = true;
            panelPrincipal.Controls.Add(lblMarca);

            ComboBox cmbMarca = CrearCombo(
                "SELECT IdMarca, Nombre FROM Marca ORDER BY Nombre",
                20, 135);

            Label lblColor = new Label();
            lblColor.Text = "Color:";
            lblColor.Location = new Point(20, 175);
            lblColor.AutoSize = true;
            panelPrincipal.Controls.Add(lblColor);

            ComboBox cmbColor = CrearCombo(
                "SELECT IdColor, Nombre FROM Color ORDER BY Nombre",
                20, 175);

            TextBox txtPrecio = CrearCampo("Precio:", 20, 215);
            TextBox txtCantidad = CrearCampo("Cantidad:", 20, 255);

            Button btnGuardar = CrearBoton("Registrar", 130, 310);

            btnGuardar.Click += (sender, e) =>
            {
                int codigo;
                decimal precio;
                int cantidad;

                if (!ValidarGorra(
                    txtCodigo.Text,
                    txtNombre.Text,
                    txtPrecio.Text,
                    txtCantidad.Text,
                    cmbMarca,
                    cmbColor,
                    out codigo,
                    out precio,
                    out cantidad))
                {
                    return;
                }

                try
                {
                    using (SqlConnection conexion = ObtenerConexionAbierta())
                    {
                        string consulta = @"
                            IF EXISTS (SELECT 1 FROM Gorra WHERE Codigo = @Codigo)
                                SELECT 1
                            ELSE
                                SELECT 0";

                        using (SqlCommand comprobar =
                            new SqlCommand(consulta, conexion))
                        {
                            comprobar.Parameters.AddWithValue("@Codigo", codigo);

                            if (Convert.ToInt32(comprobar.ExecuteScalar()) == 1)
                            {
                                MessageBox.Show("Ese código ya está registrado.");
                                return;
                            }
                        }

                        string insertar = @"
                            INSERT INTO Gorra
                            (Codigo, Nombre, IdMarca, IdColor, Precio, Cantidad)
                            VALUES
                            (@Codigo, @Nombre, @IdMarca, @IdColor, @Precio, @Cantidad)";

                        using (SqlCommand comando =
                            new SqlCommand(insertar, conexion))
                        {
                            comando.Parameters.AddWithValue("@Codigo", codigo);
                            comando.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                            comando.Parameters.AddWithValue("@IdMarca", cmbMarca.SelectedValue);
                            comando.Parameters.AddWithValue("@IdColor", cmbColor.SelectedValue);
                            comando.Parameters.AddWithValue("@Precio", precio);
                            comando.Parameters.AddWithValue("@Cantidad", cantidad);

                            comando.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(
                        "La gorra fue registrada correctamente.",
                        "Registro exitoso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    MostrarInicio();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo registrar la gorra: " + ex.Message);
                }
            };
        }

        // Displays all registered caps in a table.
        private void MostrarInventario()
        {
            PrepararSeccion("INVENTARIO");

            DataGridView tabla = new DataGridView();

            tabla.Location = new Point(15, 55);
            tabla.Size = new Size(595, 340);
            tabla.ReadOnly = true;
            tabla.AllowUserToAddRows = false;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.MultiSelect = false;

            string consulta = @"
                SELECT
                    G.Codigo,
                    G.Nombre,
                    M.Nombre AS Marca,
                    C.Nombre AS Color,
                    G.Precio,
                    G.Cantidad
                FROM Gorra G
                INNER JOIN Marca M ON G.IdMarca = M.IdMarca
                INNER JOIN Color C ON G.IdColor = C.IdColor
                ORDER BY G.Codigo";

            tabla.DataSource = ObtenerDatos(consulta);

            panelPrincipal.Controls.Add(tabla);
        }

        // Searches for a cap using its code.
        private void MostrarModificar()
        {
            PrepararSeccion("MODIFICAR GORRA");

            TextBox txtCodigo = CrearCampo("Código:", 20, 55);

            Button btnBuscar = CrearBoton("Buscar", 340, 52, 100);

            TextBox txtNombre = CrearCampo("Nombre:", 20, 110);

            Label lblMarca = new Label();
            lblMarca.Text = "Marca:";
            lblMarca.Location = new Point(20, 150);
            lblMarca.AutoSize = true;
            panelPrincipal.Controls.Add(lblMarca);

            ComboBox cmbMarca = CrearCombo(
                "SELECT IdMarca, Nombre FROM Marca ORDER BY Nombre",
                20, 150);

            Label lblColor = new Label();
            lblColor.Text = "Color:";
            lblColor.Location = new Point(20, 190);
            lblColor.AutoSize = true;
            panelPrincipal.Controls.Add(lblColor);

            ComboBox cmbColor = CrearCombo(
                "SELECT IdColor, Nombre FROM Color ORDER BY Nombre",
                20, 190);

            TextBox txtPrecio = CrearCampo("Precio:", 20, 230);
            TextBox txtCantidad = CrearCampo("Cantidad:", 20, 270);

            Button btnActualizar = CrearBoton("Guardar cambios", 130, 325);

            txtNombre.Enabled = false;
            cmbMarca.Enabled = false;
            cmbColor.Enabled = false;
            txtPrecio.Enabled = false;
            txtCantidad.Enabled = false;
            btnActualizar.Enabled = false;

            btnBuscar.Click += (sender, e) =>
            {
                int codigo;

                if (!int.TryParse(txtCodigo.Text, out codigo) || codigo <= 0)
                {
                    MessageBox.Show("Ingrese un código válido.");
                    return;
                }

                try
                {
                    using (SqlConnection conexion = ObtenerConexionAbierta())
                    {
                        string consulta = @"
                            SELECT G.Nombre, G.IdMarca, G.IdColor,
                                   G.Precio, G.Cantidad
                            FROM Gorra G
                            WHERE G.Codigo = @Codigo";

                        using (SqlCommand comando =
                            new SqlCommand(consulta, conexion))
                        {
                            comando.Parameters.AddWithValue("@Codigo", codigo);

                            using (SqlDataReader lector = comando.ExecuteReader())
                            {
                                if (lector.Read())
                                {
                                    txtNombre.Text = lector["Nombre"].ToString();
                                    txtPrecio.Text = lector["Precio"].ToString();
                                    txtCantidad.Text = lector["Cantidad"].ToString();

                                    int idMarca = Convert.ToInt32(lector["IdMarca"]);
                                    int idColor = Convert.ToInt32(lector["IdColor"]);

                                    cmbMarca.SelectedValue = idMarca;
                                    cmbColor.SelectedValue = idColor;

                                    txtNombre.Enabled = true;
                                    cmbMarca.Enabled = true;
                                    cmbColor.Enabled = true;
                                    txtPrecio.Enabled = true;
                                    txtCantidad.Enabled = true;
                                    btnActualizar.Enabled = true;
                                }
                                else
                                {
                                    MessageBox.Show("No se encontró una gorra con ese código.");
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar: " + ex.Message);
                }
            };

            btnActualizar.Click += (sender, e) =>
            {
                int codigo;
                decimal precio;
                int cantidad;

                if (!ValidarGorra(
                    txtCodigo.Text,
                    txtNombre.Text,
                    txtPrecio.Text,
                    txtCantidad.Text,
                    cmbMarca,
                    cmbColor,
                    out codigo,
                    out precio,
                    out cantidad))
                {
                    return;
                }

                try
                {
                    using (SqlConnection conexion = ObtenerConexionAbierta())
                    {
                        string consulta = @"
                            UPDATE Gorra
                            SET Nombre = @Nombre,
                                IdMarca = @IdMarca,
                                IdColor = @IdColor,
                                Precio = @Precio,
                                Cantidad = @Cantidad
                            WHERE Codigo = @Codigo";

                        using (SqlCommand comando =
                            new SqlCommand(consulta, conexion))
                        {
                            comando.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                            comando.Parameters.AddWithValue("@IdMarca", cmbMarca.SelectedValue);
                            comando.Parameters.AddWithValue("@IdColor", cmbColor.SelectedValue);
                            comando.Parameters.AddWithValue("@Precio", precio);
                            comando.Parameters.AddWithValue("@Cantidad", cantidad);
                            comando.Parameters.AddWithValue("@Codigo", codigo);

                            int filas = comando.ExecuteNonQuery();

                            if (filas > 0)
                            {
                                MessageBox.Show("La gorra fue modificada correctamente.");
                                MostrarInicio();
                            }
                            else
                            {
                                MessageBox.Show("No se encontró la gorra.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al modificar: " + ex.Message);
                }
            };
        }

        // Searches for a cap before deleting it.
        private void MostrarEliminar()
        {
            PrepararSeccion("ELIMINAR GORRA");

            TextBox txtCodigo = CrearCampo("Código:", 20, 65);

            Button btnBuscar = CrearBoton("Buscar", 340, 62, 100);

            Label lblResultado = new Label();
            lblResultado.Location = new Point(20, 125);
            lblResultado.Size = new Size(550, 90);
            lblResultado.AutoSize = false;
            lblResultado.Font = new Font("Arial", 11);
            panelPrincipal.Controls.Add(lblResultado);

            Button btnEliminar = CrearBoton("Eliminar gorra", 130, 240);
            btnEliminar.Enabled = false;

            btnBuscar.Click += (sender, e) =>
            {
                int codigo;

                if (!int.TryParse(txtCodigo.Text, out codigo) || codigo <= 0)
                {
                    MessageBox.Show("Ingrese un código válido.");
                    return;
                }

                try
                {
                    using (SqlConnection conexion = ObtenerConexionAbierta())
                    {
                        string consulta = @"
                            SELECT G.Nombre, M.Nombre AS Marca,
                                   C.Nombre AS Color, G.Precio, G.Cantidad
                            FROM Gorra G
                            INNER JOIN Marca M ON G.IdMarca = M.IdMarca
                            INNER JOIN Color C ON G.IdColor = C.IdColor
                            WHERE G.Codigo = @Codigo";

                        using (SqlCommand comando =
                            new SqlCommand(consulta, conexion))
                        {
                            comando.Parameters.AddWithValue("@Codigo", codigo);

                            using (SqlDataReader lector = comando.ExecuteReader())
                            {
                                if (lector.Read())
                                {
                                    lblResultado.Text =
                                        "Nombre: " + lector["Nombre"] +
                                        "\nMarca: " + lector["Marca"] +
                                        "\nColor: " + lector["Color"] +
                                        "\nPrecio: " + lector["Precio"] +
                                        "\nCantidad: " + lector["Cantidad"];

                                    btnEliminar.Enabled = true;
                                }
                                else
                                {
                                    lblResultado.Text = "No se encontró esa gorra.";
                                    btnEliminar.Enabled = false;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar: " + ex.Message);
                }
            };

            btnEliminar.Click += (sender, e) =>
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿Está seguro de que desea eliminar esta gorra?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta != DialogResult.Yes)
                    return;

                int codigo = Convert.ToInt32(txtCodigo.Text);

                try
                {
                    using (SqlConnection conexion = ObtenerConexionAbierta())
                    {
                        string consulta = "DELETE FROM Gorra WHERE Codigo = @Codigo";

                        using (SqlCommand comando =
                            new SqlCommand(consulta, conexion))
                        {
                            comando.Parameters.AddWithValue("@Codigo", codigo);

                            int filas = comando.ExecuteNonQuery();

                            if (filas > 0)
                            {
                                MessageBox.Show("La gorra fue eliminada correctamente.");
                                MostrarInicio();
                            }
                            else
                            {
                                MessageBox.Show("No se encontró la gorra.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            };
        }

        // Displays and registers brands or colors.
        private void MostrarCatalogo(bool esMarca)
        {
            string nombreTabla = esMarca ? "Marca" : "Color";
            string titulo = esMarca ? "MARCAS" : "COLORES";

            PrepararSeccion(titulo);

            DataGridView tabla = new DataGridView();

            tabla.Location = new Point(20, 55);
            tabla.Size = new Size(570, 215);
            tabla.ReadOnly = true;
            tabla.AllowUserToAddRows = false;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            tabla.DataSource = ObtenerDatos(
                "SELECT * FROM " + nombreTabla + " ORDER BY Nombre");

            panelPrincipal.Controls.Add(tabla);

            Label lblNuevo = new Label();
            lblNuevo.Text = "Nuevo nombre:";
            lblNuevo.Location = new Point(20, 310);
            lblNuevo.AutoSize = true;
            panelPrincipal.Controls.Add(lblNuevo);

            TextBox txtNombre = new TextBox();
            txtNombre.Location = new Point(130, 307);
            txtNombre.Width = 180;
            panelPrincipal.Controls.Add(txtNombre);

            Button btnAgregar = CrearBoton("Agregar", 340, 305, 120);

            btnAgregar.Click += (sender, e) =>
            {
                string nombre = txtNombre.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MessageBox.Show("Debe escribir un nombre.");
                    return;
                }

                try
                {
                    using (SqlConnection conexion = ObtenerConexionAbierta())
                    {
                        string comprobar = @"
                            SELECT COUNT(*)
                            FROM " + nombreTabla + @"
                            WHERE LOWER(LTRIM(RTRIM(Nombre))) =
                                  LOWER(LTRIM(RTRIM(@Nombre)))";

                        using (SqlCommand comando =
                            new SqlCommand(comprobar, conexion))
                        {
                            comando.Parameters.AddWithValue("@Nombre", nombre);

                            if (Convert.ToInt32(comando.ExecuteScalar()) > 0)
                            {
                                MessageBox.Show("Ese nombre ya está registrado.");
                                return;
                            }
                        }

                        string insertar =
                            "INSERT INTO " + nombreTabla + " (Nombre) VALUES (@Nombre)";

                        using (SqlCommand comando =
                            new SqlCommand(insertar, conexion))
                        {
                            comando.Parameters.AddWithValue("@Nombre", nombre);
                            comando.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Registro agregado correctamente.");

                    MostrarCatalogo(esMarca);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar: " + ex.Message);
                }
            };
        }

        // Tests the database connection.
        private void ProbarConexion()
        {
            try
            {
                using (SqlConnection conexion = ObtenerConexionAbierta())
                {
                    MessageBox.Show(
                        "La conexión con SQL Server fue exitosa.",
                        "Conexión correcta",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al conectar con SQL Server: " + ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {
        }

        private void panelMenu_Click(object sender, EventArgs e)
        {
        }

        private void lblEncabezado_Click(object sender, EventArgs e)
        {
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            MostrarInicio();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            MostrarRegistro();
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            MostrarInventario();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            MostrarModificar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            MostrarEliminar();
        }

        private void btnMarcas_Click(object sender, EventArgs e)
        {
            MostrarCatalogo(true);
        }

        private void btnColores_Click(object sender, EventArgs e)
        {
            MostrarCatalogo(false);
        }

        private void panelPrincipal_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}


