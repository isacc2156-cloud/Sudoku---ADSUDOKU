using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Proyecto_de_sudku.Form9;

namespace Proyecto_de_sudku
{

   
    public partial class Form8 : Form
    {

        public class Resultado
        {
            public string Nombre { get; set; }
            public string Puntuacion { get; set; }
        }

        public static class DatosJuego
        {
            public static List <Resultado> Resultados = new List<Resultado>();
        }


        private Form2 Form2;

        public Form8(Form2 frm)
        {
            InitializeComponent();
            Form2 = frm;
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            lblpuntuacion.Text = Form2.PuntuacionActual.ToString();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string nombre = txtPedirNombre.Text;
            string puntuacion = lblpuntuacion.Text;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Por favor ingresa tu nombre.");
                return;
            }

            if (!int.TryParse(lblpuntuacion.Text, out int puntos))
            {
                MessageBox.Show("La puntuación no es válida.");
                return;
            }

            DatosJuego.Resultados.Add(new Resultado
            {
                Nombre = nombre,
                Puntuacion = puntuacion
            });

            Ranking.ListaPuntuaciones.Add(new Puntuacion { Nombre = nombre, Puntos = puntos });

            MessageBox.Show("¡Puntuación guardada exitosamente.");

            Form9 f9 = new Form9();
            f9.Show();
            this.Hide();

            // Guardar en archivo de texto
            string rutaRanking = Application.StartupPath + "\\ranking.txt";
            string linea = $"{nombre},{puntuacion}";
            System.IO.File.AppendAllText(rutaRanking, linea + Environment.NewLine);
        }

        private void lblpuntuacion_Click(object sender, EventArgs e)
        {

        }
    }
}

