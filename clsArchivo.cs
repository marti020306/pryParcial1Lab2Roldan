using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Security.Permissions;

namespace pryParcial1Lab2Roldan
{
    internal class clsArchivo
    {
        public string NomArchivo = "";

        //Registro 

        public struct Articulo 
        {
            public string Codigo;
            public string Descripcion;
            public double Costo;
            public string Rubro;
            public int Stock;

        }

        //Vector 
        public Articulo[] Vector = new Articulo[100];

        //Indice 
        public int IND = 0;

        //Cargar Rubros 

        public void CargarRubros(ComboBox cmb)
        {
            cmb.Items.Clear();

            if (!File.Exists(NomArchivo))
            {
                MessageBox.Show("No se encuentra el archivo");
                return;
            }
            StreamReader AD = new StreamReader(NomArchivo);

            string DatoLeido = AD.ReadLine();

            while (DatoLeido != null)
            {
                cmb.Items.Add(DatoLeido);

                DatoLeido = AD.ReadLine();

            }
            AD.Close();

        }

        //Cargar Articulos 

        public void CargarArticulos()
        { 

            if (!File.Exists(NomArchivo))
            {
                MessageBox.Show("No se encuentra el archivo");
                return;

            }

            StreamReader AD = new StreamReader(NomArchivo);
            string DatoLeido = AD.ReadLine();  

            while (DatoLeido != null)
            {
                string[] VectorString = DatoLeido.Split(';');
                Vector[IND].Codigo = VectorString[0];
                Vector[IND].Descripcion = VectorString[1];
                Vector[IND].Costo = Convert.ToDouble(VectorString[2]);
                Vector[IND].Rubro = VectorString[3];
                Vector[IND].Stock = Convert.ToInt32(VectorString[4]);
                IND++;
                DatoLeido = AD.ReadLine();
            }
            AD.Close();



        }

       

        //Listar 

        public void ListarArticulos(DataGridView Grilla, string RubroSeleccionado, Label lblCantidad, Label lblTotal)
        {
            Grilla.Rows.Clear();

            int Cantidad = 0;
            double total = 0;
            int i = 0;

            while (i < IND)
            {
                if (Vector[i].Rubro == RubroSeleccionado)
                {

                  double ValorStock = Vector[i].Costo*Vector[i].Stock;

                    Grilla.Rows.Add(Vector[i].Codigo, Vector[i].Descripcion, Vector[i].Costo, Vector[i].Stock, ValorStock);

                    Cantidad++;

                    total += ValorStock;

                    
                }
                i++;
            }
            lblCantidad.Text = Cantidad.ToString();
            lblTotal.Text = total.ToString();

            


        }

        //Exportar

        public void Exportar(DataGridView Grilla, string Destino)
        {

            StreamWriter AD =new StreamWriter( NomArchivo,false);
             
          
            int i = 0;

            while (i < Grilla.Rows.Count - 1)
            {
                AD.Write(
                    Grilla.Rows[i].Cells[0].Value);

                AD.Write(";");

                AD.Write(
                    Grilla.Rows[i].Cells[1].Value);

                AD.Write(";");

                AD.Write(
                    Grilla.Rows[i].Cells[2].Value);

                AD.Write(";");

                AD.Write(
                    Grilla.Rows[i].Cells[3].Value);

                AD.Write(";");

                AD.WriteLine(
                    Grilla.Rows[i].Cells[4].Value);

                i++;
            }
            AD.Close();


        }
        





    }

}
