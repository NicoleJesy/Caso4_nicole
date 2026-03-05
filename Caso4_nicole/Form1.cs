using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caso4_nicole
{
    public partial class frmFacturas : Form
    {
        public frmFacturas()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        
        {
                txtNumFact.Clear();
                txtMontoFact.Clear();
                txtFechaFact.Clear();
                txtNumFact.Focus();
           
        }

      
        private void Form1_Load(object sender, EventArgs e)
        {
            lvFacturas.View = View.Details;

            lvFacturas.Columns.Add("NUM FACTURA", 100);
            lvFacturas.Columns.Add("FECHA", 100);
            lvFacturas.Columns.Add("MONTO", 100);

        }

        private void btnResgistrar_Click(object sender, EventArgs e)
        {
            
            int numFactura = int.Parse(txtNumFact.Text);
            DateTime fechaFact = DateTime.Parse(txtFechaFact.Text);
            double montoFact = double.Parse(txtMontoFact.Text);

          
            Factura objF = new Factura(numFactura, fechaFact, montoFact);

          
            ListViewItem fila = new ListViewItem(objF.numFactura.ToString());
            fila.SubItems.Add(objF.fechaFact.ToShortDateString());
            fila.SubItems.Add(objF.montoFact.ToString("C")); 
            lvFacturas.Items.Add(fila);

            lblTotalFact.Text = objF.totalFacturas().ToString();
            lblTotalSub.Text = objF.calculaTotalSubtotal().ToString("C");
            lblComision.Text = objF.calculaComision().ToString("C");

         
            txtNumFact.Clear();
            txtMontoFact.Clear();
            txtNumFact.Focus();
        
        }

           

        private void lblFecha_Click(object sender, EventArgs e)
        {
            lblFecha.Text = DateTime.Now.ToShortDateString();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (lvFacturas.SelectedItems.Count > 0)
            {
                lvFacturas.Items.Remove(lvFacturas.SelectedItems[0]);
            }
            else
            {
                MessageBox.Show("Seleccione una factura para eliminar");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
