using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Consecionaria._1
{
    public partial class Autos : Form
    {
        public Autos()
        {
            InitializeComponent();
            ListaAutos();
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Autos_Load(object sender, EventArgs e)
        {

        }

        private void ListaAutos()
        {
            List<Auto> Autos = new List<Auto>();

            Autos.Add(new Auto("1", "2000", "Mazda", "Blanco", "$2000"));
            Autos.Add(new Auto("2", "2013", "Renault", "Blanco", "$5000"));
            Autos.Add(new Auto("3", "2010", "Toyota", "Negro", "$13000"));
            Autos.Add(new Auto("4", "2015", "Porche", "Gris", "$22000"));

            foreach (Auto a in Autos)
            {
                int rowIndex = dataGridView1.Rows.Add();
                dataGridView1.Rows[rowIndex].Cells[0].Value = a.ID;
                dataGridView1.Rows[rowIndex].Cells[1].Value = a.Modelo;
                dataGridView1.Rows[rowIndex].Cells[2].Value = a.Marca;
                dataGridView1.Rows[rowIndex].Cells[3].Value = a.Color;
                dataGridView1.Rows[rowIndex].Cells[4].Value = a.Precio;

            }

        }

        private void btoCompra_Click(object sender, EventArgs e)
        {
            Compra compra = new Compra();
            compra.Show();
        }

        private void salir_Click(object sender, EventArgs e)
        {
           Form1 form1 = new Form1();
            form1.Show();
        }
    }
}
