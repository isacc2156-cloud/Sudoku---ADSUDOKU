using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_de_sudku
{
    public partial class Form7 : Form
    {

        private void IniciarMusica()
        {
            SoundPlayer player = new SoundPlayer("SadTrumpet.wav.wav");
            player.Play();

        }
        public Form7()
        {
            IniciarMusica();
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            timer1.Start();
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
                Form1 INICIO = new Form1(); // Crea una instancia de Form2
                INICIO.Show(); // Muestra el formulario del sudoku
                this.Hide(); // Oculta el formulario actual (Form5)
            }
        }
    }
}
