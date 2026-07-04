using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_de_sudku
{
    public partial class Form4 : Form
    {
        private Form formularioAnterior;

        public Form4(Form anterior)
        {
            InitializeComponent();
            formularioAnterior = anterior;
        }

        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (formularioAnterior != null)
            {
                formularioAnterior.Show(); // Muestra el Form3 original
                this.Close();              // Cierra Form4
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            formularioAnterior.Show();
            this.Close();
        }
    }
}
