using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryMendezClientes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void btnCargar_Click(object sender, EventArgs e)
        {
           
            if (Vector.IND < Vector.Clientes.Length)
            {


                Vector.Clientes[Vector.IND].Codigo = Convert.ToInt32(txtCodigo.Text);
                Vector.Clientes[Vector.IND].Usuario = txtUsuario.Text;
                Vector.Clientes[Vector.IND].Deuda = Convert.ToDecimal(txtDeuda.Text);
                Vector.Clientes[Vector.IND].Limite = Convert.ToDecimal(txtLimiteCredito.Text);
                Vector.IND++;
                Listar();
                MessageBox.Show("Los datos se cargaron correctamente");
                txtCodigo.Text = "";
                txtUsuario.Text = "";
                txtDeuda.Text = "";
                txtLimiteCredito.Text = "";
                
            }
            else
            {
                MessageBox.Show("No es posible cargar mas datos");
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            Listar();





        }
        private void Listar()
        {
            Decimal Total = 0;
            dataGridView1.Rows.Clear();
            for (Int32 i = 0; i < Vector.IND; i++)
            {
                dataGridView1.Rows.Add(Vector.Clientes[i].Codigo, Vector.Clientes[i].Usuario, Vector.Clientes[i].Limite, Vector.Clientes[i].Deuda);
                Total = Total + Vector.Clientes[i].Deuda;
            }
            lblDeuda.Text = Total.ToString();






        }
        private void comprobar()
        {
            if (txtCodigo.Text != "" && txtUsuario.Text != "" && txtDeuda.Text != "" && txtLimiteCredito.Text != "")
            {
                btnCargar.Enabled = true;

            }
            else
            {
                btnCargar.Enabled = false;
            }
        }
        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {
            comprobar();
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            comprobar();
        }

        private void txtDeuda_TextChanged(object sender, EventArgs e)
        {
            comprobar();
        }

        private void txtLimiteCredito_TextChanged(object sender, EventArgs e)
        {
            comprobar();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
    
    
    
}
