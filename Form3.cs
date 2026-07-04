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
    public partial class Form3 : Form
    {
        private SoundPlayer player;
        private bool estaSonando = true;
        



        private Form formularioAnterior;

        public Form3()
        {
            InitializeComponent();
            player = new SoundPlayer("paper.wav.wav");
        }

        // Constructor con parámetro (nuevo)
        public Form3(Form anterior)
        {
            InitializeComponent();
            formularioAnterior = anterior;
            player = new SoundPlayer("sonido_menu.wav");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿ Desea salir de la aplicación? ", "ADSUDOKU", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3) == DialogResult.Yes)  // Esta linea sirve para mostrar un mensaje de confirmación al momento de darle salir de la app
            {
                Application.Exit();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 VENTANACOMOJUGAR = new Form4(this); // Pasa la referencia del formulario actual
            VENTANACOMOJUGAR.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 INICIO = new Form1(); // Crea una instancia de Form4 (COMO JUGAR)
            INICIO.Show(); // Muestra el formulario de las instrucciones de como jugar
            this.Hide(); // Oculta el formulario actual (Form1)
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (formularioAnterior != null)
            {
                formularioAnterior.Show(); // vuelve al form que abrió el menú
                this.Close(); // cierra el menú
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (player == null)
            {
                player = new SoundPlayer("paper.wav.wav"); // O el archivo que corresponda
            }

            if (estaSonando == false)
            {
                // Recarga el archivo por si acaso
                player.Stop();
                player = new SoundPlayer("paper.wav.wav");
                player.Play();
                estaSonando = true; // Cambiamos el estado
            }
            else
            {
                player.Stop();
                estaSonando = false; // Cambiamos el estado
            }
        }

        private void button2_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }
    }
}
