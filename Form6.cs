using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_de_sudku
{
    public partial class Form6 : Form
    {
        private Form2 frm; // Campo para almacenar la instancia de Form2

        private void IniciarMusica()
        {
            SoundPlayer player = new SoundPlayer("Victoria.wav.wav");
            player.Play();
            
        }
        public Form6(Form2 frm)
        {
            this.frm = frm;
            IniciarMusica();
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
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
                Form8 VentanaPedirnombre = new Form8(frm); // Crea ventana de felicitaciones correctamente
                VentanaPedirnombre.Show(); // Muestra la ventana
                this.Hide(); // Oculta el formulario actual
            }
        }
    }
}
