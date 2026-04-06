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
        //declaracion de un Registro
        private struct Regcli
        {
            public Int32 Codigo;
            public string Usuario;
            public decimal Deuda;
            public decimal Limite;
        }
        //declaracion del vector
        private Regcli[] Clientes = new Regcli[10];

        //declaracion del indice
        private Int32 IND = 0;
        private void btnCargar_Click(object sender, EventArgs e)
        {
           
            if (IND < Clientes.Length)
            {


                Clientes[IND].Codigo = Convert.ToInt32(txtCodigo.Text);
                Clientes[IND].Usuario = txtUsuario.Text;
                Clientes[IND].Deuda = Convert.ToDecimal(txtDeuda.Text);
                Clientes[IND].Limite = Convert.ToDecimal(txtLimiteCredito.Text);
                IND++;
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
            for (Int32 i = 0; i < IND; i++)
            {
                dataGridView1.Rows.Add(Clientes[i].Codigo, Clientes[i].Usuario, Clientes[i].Limite, Clientes[i].Deuda);
                Total = Total + Clientes[i].Deuda;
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
    }
    
    
    
}
