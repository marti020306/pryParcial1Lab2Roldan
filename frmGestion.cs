using pryParcial1Lab2Roldan;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryParcial2Lab2Roldan
{
    public partial class frmGestion : Form
    {
        clsArticulo articulos = new clsArticulo();
        string rubroActual = "";
        private PrintDialog prtVentana = new PrintDialog();
        private System.Drawing.Printing.PrintDocument prtDocumento = new System.Drawing.Printing.PrintDocument();

        public frmGestion()
        {
            InitializeComponent();
            prtDocumento.PrintPage += prtDocumento_PrintPage;
        }

        private void frmGestion_Load(object sender, EventArgs e)
        {
            articulos.CargarRubros(cmbRubros);
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (cmbRubros.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un rubro");
                return;
            }
            rubroActual = cmbRubros.Text;
            articulos.ListarArticulos(dgvArticulos, rubroActual, lblCantidad, lblTotal);
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.Rows.Count == 0)
            {
                MessageBox.Show("Primero consulte un rubro para exportar");
                return;
            }

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Title = "Guardar exportación";
            dlg.Filter = "Archivo CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
            dlg.FileName = "EXPORTADO_" + rubroActual + ".csv";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                articulos.Exportar(dgvArticulos, dlg.FileName);
                MessageBox.Show("Los artículos fueron exportados correctamente");
            }
        }

       

        private void prtDocumento_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            articulos.Imprimir(e, rubroActual);
        }

        private void lnkDatos_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDatosAlumno frm = new frmDatosAlumno();
            frm.ShowDialog();
        }

        private void btnImprimir_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rubroActual))
            {
                MessageBox.Show("Primero consulte un rubro para imprimir");
                return;
            }

            if (prtVentana.ShowDialog() == DialogResult.OK)
            {
                prtDocumento.PrinterSettings = prtVentana.PrinterSettings;
                prtDocumento.Print();
                MessageBox.Show("Reporte Impreso Correctamente");
            }
        }
    }
}