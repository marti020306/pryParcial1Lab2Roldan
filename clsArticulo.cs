using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace pryParcial1Lab2Roldan
{
    internal class clsArticulo
    {
        private string CadenaConexion;
        private OleDbConnection conexion = new OleDbConnection();
        private OleDbCommand comando = new OleDbCommand();
        private OleDbDataAdapter adaptador;

        public clsArticulo()
        {
            string dbPath = Path.Combine(Application.StartupPath, "BdArticulos1.accdb");
            if (!File.Exists(dbPath))
            {
                MessageBox.Show("No se encontró el archivo de base de datos en: " + dbPath);
            }
            CadenaConexion = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;";
        }

        // Cargar rubros desde tabla Rubro
        public void CargarRubros(ComboBox cmb)
        {
            cmb.Items.Clear();
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText = "SELECT NombreRub FROM Rubro";

                using (OleDbDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                        cmb.Items.Add(lector["NombreRub"].ToString());
                }

                conexion.Close();
            }
            catch (OleDbException ex)
            {
                MostrarErrorProveedorNoRegistrado(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar rubros: " + ex.Message);
            }
        }

        // Listar artículos filtrando por rubro
        public void ListarArticulos(DataGridView grilla, string rubroSeleccionado,
                                    Label lblCantidad, Label lblTotal)
        {
            grilla.Rows.Clear();
            int cantidad = 0;
            double total = 0;

            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText =
                    "SELECT Codigo, Descripcion, Costo, Stock FROM Articulos WHERE Rubro = @rubro";
                comando.Parameters.Clear();
                comando.Parameters.AddWithValue("@rubro", rubroSeleccionado);

                adaptador = new OleDbDataAdapter(comando);
                DataSet ds = new DataSet();
                adaptador.Fill(ds, "Articulos");
                conexion.Close();

                foreach (DataRow fila in ds.Tables["Articulos"].Rows)
                {
                    double costo = Convert.ToDouble(fila["Costo"]);
                    int stock = Convert.ToInt32(fila["Stock"]);
                    double valorStock = costo * stock;

                    grilla.Rows.Add(
                        fila["Codigo"].ToString(),
                        fila["Descripcion"].ToString(),
                        costo,
                        stock,
                        valorStock);

                    cantidad++;
                    total += valorStock;
                }

                lblCantidad.Text = cantidad.ToString();
                lblTotal.Text = total.ToString("F2");
            }
            catch (OleDbException ex)
            {
                MostrarErrorProveedorNoRegistrado(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar artículos: " + ex.Message);
            }
        }

        // Exportar grilla a CSV con ruta elegida por el usuario
        public void Exportar(DataGridView grilla, string rutaDestino)
        {
            try
            {
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(rutaDestino, false))
                {
                    foreach (DataGridViewRow fila in grilla.Rows)
                    {
                        if (fila.IsNewRow) continue;
                        sw.WriteLine(
                            fila.Cells[0].Value + ";" +
                            fila.Cells[1].Value + ";" +
                            fila.Cells[2].Value + ";" +
                            fila.Cells[3].Value + ";" +
                            fila.Cells[4].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message);
            }
        }

        // Imprimir listado
        public void Imprimir(System.Drawing.Printing.PrintPageEventArgs reporte, string rubroSeleccionado)
        {
            try
            {
                System.Drawing.Font letraTitulo1 = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold);
                System.Drawing.Font letraTitulo2 = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
                System.Drawing.Font letraTexto = new System.Drawing.Font("Arial", 9);
                int y = 60;

                reporte.Graphics.DrawString(
                    "Listado de Artículos  -  Rubro: " + rubroSeleccionado,
                    letraTitulo1, System.Drawing.Brushes.DarkBlue, 50, 20);

                reporte.Graphics.DrawString("Código", letraTitulo2, System.Drawing.Brushes.Blue, 50, y);
                reporte.Graphics.DrawString("Descripción", letraTitulo2, System.Drawing.Brushes.Blue, 170, y);
                reporte.Graphics.DrawString("Costo", letraTitulo2, System.Drawing.Brushes.Blue, 460, y);
                reporte.Graphics.DrawString("Stock", letraTitulo2, System.Drawing.Brushes.Blue, 540, y);
                reporte.Graphics.DrawString("Valor Stock", letraTitulo2, System.Drawing.Brushes.Blue, 620, y);
                y += 18;

                reporte.Graphics.DrawLine(System.Drawing.Pens.Gray, 50, y, 760, y);
                y += 6;

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText =
                    "SELECT Codigo, Descripcion, Costo, Stock FROM Articulos WHERE Rubro = @rubro";
                comando.Parameters.Clear();
                comando.Parameters.AddWithValue("@rubro", rubroSeleccionado);

                adaptador = new OleDbDataAdapter(comando);
                DataSet ds = new DataSet();
                adaptador.Fill(ds, "Articulos");
                conexion.Close();

                foreach (DataRow fila in ds.Tables["Articulos"].Rows)
                {
                    double costo = Convert.ToDouble(fila["Costo"]);
                    int stock = Convert.ToInt32(fila["Stock"]);
                    double val = costo * stock;

                    reporte.Graphics.DrawString(fila["Codigo"].ToString(), letraTexto, System.Drawing.Brushes.Black, 50, y);
                    reporte.Graphics.DrawString(fila["Descripcion"].ToString(), letraTexto, System.Drawing.Brushes.Black, 170, y);
                    reporte.Graphics.DrawString(costo.ToString("F2"), letraTexto, System.Drawing.Brushes.Black, 460, y);
                    reporte.Graphics.DrawString(stock.ToString(), letraTexto, System.Drawing.Brushes.Black, 540, y);
                    reporte.Graphics.DrawString(val.ToString("F2"), letraTexto, System.Drawing.Brushes.Black, 620, y);
                    y += 16;
                }
            }
            catch (OleDbException ex)
            {
                MostrarErrorProveedorNoRegistrado(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al imprimir: " + ex.Message);
            }
        }

        private void MostrarErrorProveedorNoRegistrado(OleDbException ex)
        {
            if (ex.Message.IndexOf("ACE.OLEDB", StringComparison.OrdinalIgnoreCase) >= 0 ||
                ex.Message.IndexOf("provider", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                MessageBox.Show("Proveedor OLE DB para Access no registrado. Instala Microsoft Access Database Engine y ajusta la plataforma del proyecto a la misma arquitectura (x86/x64).");
            }
            else
            {
                MessageBox.Show("Error OLEDB: " + ex.Message);
            }
        }
    }
}