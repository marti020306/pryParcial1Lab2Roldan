using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryParcial1Lab2Roldan
{
    public partial class frmGestion : Form
    {
        clsArchivo Rubros = new clsArchivo();

        clsArchivo Articulos = new clsArchivo();
        public frmGestion()
        {
            InitializeComponent();
        }

        private void frmGestion_Load(object sender, EventArgs e)
        {
            Rubros.NomArchivo = "RUBROS.csv";
            Articulos.NomArchivo = "ARTICULOS.csv";


            Rubros.CargarRubros(cmbRubros);
            Articulos.CargarArticulos();



        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (cmbRubros.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Seleccione un rubro");

                return;
            }

            Articulos.ListarArticulos(
                dgvArticulos,
                cmbRubros.Text,
                lblCantidad,
                lblTotal
            );
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (cmbRubros.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Primero seleccione un rubro");

                return;
            }

            clsArchivo x = new clsArchivo();
            x.NomArchivo = "EXPORTADO.csv";
            x.Exportar(dgvArticulos, x.NomArchivo);
            MessageBox.Show( "Los artículos fueron exportados");
               


        }

        private void lnkDatos_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDatosAlumno frm = new frmDatosAlumno();
            frm.ShowDialog();
        }
    }
}
