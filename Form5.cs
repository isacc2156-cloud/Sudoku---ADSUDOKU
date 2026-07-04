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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            timer1.Start(); // Inicia el temporizador cuando se carga el formulario
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < 100)
            {
                progressBar1.Value += 2; // Incrementa el valor de la barra de progreso en 2

                label1.Text = progressBar1.Value.ToString() + "%"; // Actualiza el texto del label con el valor actual de la barra de progreso
            }
            else
            {
                timer1.Stop(); // Detiene el temporizador cuando la barra de progreso alcanza 100
                Form2 ventanaSudoku = new Form2(); // Crea una instancia de Form2
                ventanaSudoku.Show(); // Muestra el formulario del sudoku
                this.Hide(); // Oculta el formulario actual (Form5)
            }
        }
    }
}
