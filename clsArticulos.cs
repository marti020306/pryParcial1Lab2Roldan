using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace pryParcial2Lab2Roldan
{
    internal class clsArticulo
    {
        private string CadenaConexion = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=BdArticulos1.accdb;";
        private OleDbConnection conexion = new OleDbConnection();
        private OleDbCommand comando = new OleDbCommand();
        private OleDbDataAdapter adaptador;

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
                comando.CommandText = "SELECT NombreRubro FROM Rubro";

                OleDbDataReader lector = comando.ExecuteReader();
                while (lector.Read())
                    cmb.Items.Add(lector["NombreRubro"].ToString());

                lector.Close();
                conexion.Close();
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
        public void Imprimir(PrintPageEventArgs reporte, string rubroSeleccionado)
        {
            try
            {
                Font letraTitulo1 = new Font("Arial", 16, FontStyle.Bold);
                Font letraTitulo2 = new Font("Arial", 10, FontStyle.Bold);
                Font letraTexto = new Font("Arial", 9);
                int y = 60;

                reporte.Graphics.DrawString(
                    "Listado de Artículos  -  Rubro: " + rubroSeleccionado,
                    letraTitulo1, Brushes.DarkBlue, 50, 20);

                reporte.Graphics.DrawString("Código", letraTitulo2, Brushes.Blue, 50, y);
                reporte.Graphics.DrawString("Descripción", letraTitulo2, Brushes.Blue, 170, y);
                reporte.Graphics.DrawString("Costo", letraTitulo2, Brushes.Blue, 460, y);
                reporte.Graphics.DrawString("Stock", letraTitulo2, Brushes.Blue, 540, y);
                reporte.Graphics.DrawString("Valor Stock", letraTitulo2, Brushes.Blue, 620, y);
                y += 18;

                reporte.Graphics.DrawLine(Pens.Gray, 50, y, 760, y);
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

                    reporte.Graphics.DrawString(fila["Codigo"].ToString(), letraTexto, Brushes.Black, 50, y);
                    reporte.Graphics.DrawString(fila["Descripcion"].ToString(), letraTexto, Brushes.Black, 170, y);
                    reporte.Graphics.DrawString(costo.ToString("F2"), letraTexto, Brushes.Black, 460, y);
                    reporte.Graphics.DrawString(stock.ToString(), letraTexto, Brushes.Black, 540, y);
                    reporte.Graphics.DrawString(val.ToString("F2"), letraTexto, Brushes.Black, 620, y);
                    y += 16;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al imprimir: " + ex.Message);
            }
        }
    }
}
