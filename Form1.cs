using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace Proyecto_de_sudku
{
    public partial class Form1 : Form
    {
        private void IniciarMusica()
        {
            SoundPlayer player = new SoundPlayer("paper.wav.wav");
            player.PlayLooping();
        }
        public Form1()
        {
            InitializeComponent();
            IniciarMusica();
        }

        
        
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

           
            Form5 ventanaSudoku = new Form5(); // Crea una instancia de Form2
            ventanaSudoku.Show(); // Muestra el formulario delsudoku
            this.Hide(); // Oculta el formulario actual (Form1)
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 menudeinstrucciones = new Form3(this); // le paso el formulario actual
            menudeinstrucciones.Show();
            this.Hide();
        }

        private void btnCargarPartida_Click(object sender, EventArgs e)
        {
            // Abrimos un diálogo para que el jugador seleccione una partida
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.InitialDirectory = Application.StartupPath + "\\Partidas"; // Carpeta "Partidas"
            openDialog.Filter = "Archivos de texto (*.txt)|*.txt"; // Solo txt
            openDialog.Title = "Cargar partida de Sudoku";

            // Si no se selecciona nada → salir
            if (openDialog.ShowDialog() != DialogResult.OK)
                return;

            // Leemos todas las líneas del archivo seleccionado
            string[] lineas = System.IO.File.ReadAllLines(openDialog.FileName);

            // Creamos estructuras para guardar los datos
            int[,] tableroJuego = new int[9, 9];
            bool[,] esFija = new bool[9, 9];
            int errores = 0;
            int[,] tableroResuelto = new int[9, 9];

            // Reconstruimos el tablero guardado
            for (int fila = 0; fila < 9; fila++)
            {
                string[] celdas = lineas[fila].Split(';'); // Dividimos cada fila
                for (int col = 0; col < 9; col++)
                {
                    string[] datos = celdas[col].Split(','); // Separamos valor y fijo/variable
                    tableroJuego[fila, col] = int.Parse(datos[0]); // Número
                    esFija[fila, col] = datos[1] == "1";          // Si era fija
                }
            }

            // Cargamos el número de errores (línea 10 del archivo)
            if (lineas[9].StartsWith("Errores:"))
                errores = int.Parse(lineas[9].Substring(8));

            // Cargamos el tablero resuelto (a partir de línea 11)
            for (int fila = 0; fila < 9; fila++)
            {
                string[] nums = lineas[10 + fila].Split(',');
                for (int col = 0; col < 9; col++)
                    tableroResuelto[fila, col] = int.Parse(nums[col]);
            }

            // Creamos una nueva ventana de juego con los datos cargados
            Form2 ventanaSudoku = new Form2();
            ventanaSudoku.CargarPartida(tableroJuego, esFija, errores, tableroResuelto);
            ventanaSudoku.Show();

            // Ocultamos el menú principal
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Definimos la ruta donde vamos a guardar las partidas.
            // Application.StartupPath devuelve la carpeta donde está el ejecutable del programa.
            // A esa ruta le agregamos "\Partidas" para que quede dentro una subcarpeta llamada Partidas.
            string carpetaPartidas = Application.StartupPath + "\\Partidas";

            // Verificamos si la carpeta "Partidas" NO existe todavía.
            // Directory.Exists devuelve true si la carpeta ya está creada, false si no existe.
            if (!System.IO.Directory.Exists(carpetaPartidas))
            {
                // Si la carpeta no existe, la creamos con CreateDirectory.
                // Esto asegura que al iniciar el programa siempre exista una carpeta lista
                // para guardar o cargar las partidas, sin que el usuario tenga que crearla manualmente.
                System.IO.Directory.CreateDirectory(carpetaPartidas);
            }
        }

        private void btnborrarpartidas_Click(object sender, EventArgs e)
        {
            
                try
                {
                    // Carpeta donde se guardan las partidas
                    string carpetaPartidas = Application.StartupPath + "\\Partidas";

                    // Revisamos si hay archivos para borrar
                    string[] archivos = System.IO.Directory.GetFiles(carpetaPartidas, "*.txt");
                    if (archivos.Length == 0)
                    {
                        MessageBox.Show("No hay partidas guardadas para borrar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Abrimos un diálogo de selección de archivo
                    OpenFileDialog openDialog = new OpenFileDialog();
                    openDialog.InitialDirectory = carpetaPartidas;
                    openDialog.Filter = "Archivos de partida (*.txt)|*.txt";
                    openDialog.Title = "Selecciona la partida que deseas borrar";

                    if (openDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Confirmamos antes de borrar
                        DialogResult respuesta = MessageBox.Show(
                            "¿Seguro que deseas borrar la partida seleccionada?",
                            "Confirmar borrado",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (respuesta == DialogResult.Yes)
                        {
                            System.IO.File.Delete(openDialog.FileName); // Borramos el archivo
                            MessageBox.Show("Partida eliminada correctamente.", "Borrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al borrar la partida: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form9 f9 = new Form9();
            f9.Show();
            this.Hide();
        }
    }
}
