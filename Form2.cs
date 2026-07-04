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

    
    public partial class Form2 : Form // Declaración del formulario principal de Sudoku
    {

        public int PuntuacionActual  // Propiedad para acceder a la puntuación actual del jugador en el form8
        {
            get { return puntuacion; } // Devuelve la puntuación actual
        }


        private int puntuacion = 0; // Puntuación actual del jugador
        int segundos = 0; // Segundos transcurridos en el cronómetro
        private bool partidaCargada = false; // Indica si se ha cargado una partida guardada

        public void Validarsolonumerosdel1al9(object sender, KeyPressEventArgs e) // Valida que solo se ingresen números del 1 al 9 en los TextBox
        {
            TextBox textBox = sender as TextBox; // Obtiene el TextBox que disparó el evento
            if (e.KeyChar == (char)Keys.Back) // Permite borrar con la tecla retroceso
                return;
            if (!char.IsDigit(e.KeyChar) || (e.KeyChar == '0') || (textBox.Text.Length > 0)) // Bloquea cualquier carácter que no sea dígito, el '0' y más de un dígito
                e.Handled = true; // Cancela la entrada si no cumple las condiciones
        }

        int[,] tableroResuelto = { // Matriz con la solución completa del Sudoku (se reemplaza al generar un juego nuevo)
            {0,0,0,0,0,0,0,0,0},
            {0,0,0,0,0,0,0,0,0},
            {0,0,0,0,0,0,0,0,0},
            {0,0,0,0,0,0,0,0,0},
            {0,0,0,0,0,0,0,0,0},
            {0,0,0,0,0,0,0,0,0},
            {0,0,0,0,0,0,0,0,0},
            {0,0,0,0,0,0,0,0,0},
            {0,0,0,0,0,0,0,0,0}
        };

        int[,] tableroJuego; // Matriz que representa el tablero actual con huecos

        TextBox[,] cajas = new TextBox[9, 9]; // Matriz para acceder a los 81 TextBox del tablero

        private int errores = 0; // Contador de errores cometidos por el usuario
        private const int maxErrores = 3; // Número máximo de errores permitidos antes de perder
        private bool juegoTerminado = false; // Indica si el juego ha finalizado

        private int[,] ultimoNumeroIncorrecto = new int[9, 9]; // Matriz para rastrear el último número incorrecto ingresado en cada casilla y evitar restar puntos repetidos
        private bool[,] casillaAcertada = new bool[9, 9];  // Matriz para rastrear si una casilla ha sido acertada correctamente y evitar sumar puntos repetidos

        public Form2() // Constructor del formulario
        {
            InitializeComponent(); // Inicializa los componentes visuales del formulario

            cajas = new TextBox[9, 9] // Asigna los 81 TextBox a la matriz para fácil acceso
            {
                { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, textBox9 },
                { textBox10, textBox11, textBox12, textBox13, textBox14, textBox15, textBox16, textBox17, textBox18 },
                { textBox19, textBox20, textBox21, textBox22, textBox23, textBox24, textBox25, textBox26, textBox27 },
                { textBox28, textBox29, textBox30, textBox31, textBox32, textBox33, textBox34, textBox35, textBox36 },
                { textBox37, textBox38, textBox39, textBox40, textBox41, textBox42, textBox43, textBox44, textBox45 },
                { textBox46, textBox47, textBox48, textBox49, textBox50, textBox51, textBox52, textBox53, textBox54 },
                { textBox55, textBox56, textBox57, textBox58, textBox59, textBox60, textBox61, textBox62, textBox63 },
                { textBox64, textBox65, textBox66, textBox67, textBox68, textBox69, textBox70, textBox71, textBox72 },
                { textBox73, textBox74, textBox75, textBox76, textBox77, textBox78, textBox79, textBox80, textBox81 }
            };

            for (int fila = 0; fila < 9; fila++) // Recorre todas las filas del tablero
            {
                for (int col = 0; col < 9; col++) // Recorre todas las columnas del tablero
                {
                    cajas[fila, col].KeyPress += Validarsolonumerosdel1al9; // Asocia el evento de validación a cada TextBox
                }
            }

        }
        private void Form2_Load(object sender, EventArgs e) // Evento que se ejecuta al cargar el formulario
        {
            timer1.Start(); // Inicia el temporizador del cronómetro
            IniciarMusica(); // Inicia la música de fondo
            timer1.Interval = 1000; // Establece el intervalo del temporizador en 1 segundo
            

            if (!partidaCargada) // Si no se ha cargado una partida, genera un juego nuevo
                GenerarJuego();

            ConectarEventos(); // Conecta los eventos de los TextBox para validar jugadas
        }

        private void button1_Click_1(object sender, EventArgs e) // Evento para volver al menú principal
        {
            Form3 menu = new Form3(this); // Crea el formulario del menú y le pasa el actual
            menu.Show(); // Muestra el menú
            this.Hide(); // Oculta el formulario actual
        }

   

        private void GenerarJuego() // Genera un nuevo tablero de Sudoku con huecos
        {

            puntuacion = 0; // Reinicia la puntuación
            lblPuntuacion.Text = $"Puntuación: {puntuacion}"; // Actualiza la puntuación en la interfaz

            lblContadorErrores.Text = $"Errores: 0/{maxErrores}"; // Actualiza el contador de errores
            errores = 0; // Reinicia el contador de errores
            juegoTerminado = false; // Permite seguir jugando

            tableroResuelto = GenerarTableroResueltoAleatorio(); // Genera una solución aleatoria
            tableroJuego = (int[,])tableroResuelto.Clone(); // Copia la solución para el tablero de juego

            Random rnd = new Random(); // Generador de números aleatorios
            int vaciados = 0; // Contador de casillas vaciadas
            int maxHuecos = 40; // Número máximo de huecos (dificultad)
            List<(int, int)> posiciones = new List<(int, int)>(); // Lista de posiciones del tablero
            for (int f = 0; f < 9; f++)
                for (int c = 0; c < 9; c++)
                    posiciones.Add((f, c)); // Agrega todas las posiciones a la lista
            posiciones = posiciones.OrderBy(x => rnd.Next()).ToList(); // Mezcla las posiciones aleatoriamente

            foreach (var (fila, col) in posiciones) // Recorre las posiciones mezcladas
            {
                int respaldo = tableroJuego[fila, col]; // Guarda el valor original de la casilla
                tableroJuego[fila, col] = 0; // Vacía la casilla

                int[,] copia = (int[,])tableroJuego.Clone(); // Copia el tablero para validar unicidad
                if (ContarSoluciones(copia) != 1) // Si el tablero no tiene solución única
                {
                    tableroJuego[fila, col] = respaldo; // Restaura el valor original
                }
                else
                {
                    vaciados++; // Incrementa el contador de huecos
                    if (vaciados >= maxHuecos) // Si llegó al máximo de huecos
                    break; // Sale del bucle
                }
            }

            for (int fila = 0; fila < 9; fila++) // Recorre todas las filas
            {
                for (int col = 0; col < 9; col++) // Recorre todas las columnas
                {
                    cajas[fila, col].TextAlign = HorizontalAlignment.Center; // Centra el texto en la celda
                    cajas[fila, col].BackColor = Color.FromArgb(10, 15, 35); // Color de fondo de la celda

                    if (tableroJuego[fila, col] == 0) // Si la casilla está vacía
                    {
                        cajas[fila, col].Text = ""; // Muestra vacío
                        cajas[fila, col].ReadOnly = false; // Permite editar
                        cajas[fila, col].ForeColor = Color.White; // Color del texto
                    }
                    else // Si la casilla tiene número fijo
                    {
                        cajas[fila, col].Text = tableroJuego[fila, col].ToString(); // Muestra el número
                        cajas[fila, col].ReadOnly = true; // No permite editar
                        cajas[fila, col].ForeColor = Color.White; // Color del texto
                    }
                }
            }
        }

        private bool EsValido(int[,] tablero, int fila, int col, int numero) // Valida si un número puede colocarse en la casilla
        {
            for (int i = 0; i < 9; i++)
                if (tablero[fila, i] == numero) return false; // Verifica que no esté en la fila

            for (int i = 0; i < 9; i++)
                if (tablero[i, col] == numero) return false; // Verifica que no esté en la columna

            int startRow = (fila / 3) * 3; // Calcula el inicio del subcuadro 3x3
            int startCol = (col / 3) * 3;
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (tablero[startRow + i, startCol + j] == numero) return false; // Verifica que no esté en el subcuadro

            return true; // Si pasa todas las validaciones, es válido
        }

        private void ConectarEventos()  // Conecta los eventos de los TextBox para validar las jugadas del usuario
        {
            for (int fila = 0; fila < 9; fila++) // Recorre todas las filas
            {
                for (int col = 0; col < 9; col++) // Recorre todas las columnas
                { 
                    int f = fila; // Captura la fila actual para el cierre
                    int c = col; // Captura la columna actual para el cierre

                    cajas[fila, col].TextChanged += (s, ev) =>
                    {
                        if (!cajas[f, c].ReadOnly)
                        {
                            if (int.TryParse(cajas[f, c].Text, out int numero))
                            {
                                if (EsValido(tableroJuego, f, c, numero))
                                {
                                    tableroJuego[f, c] = numero;
                                    if (numero == tableroResuelto[f, c])
                                    {
                                        cajas[f, c].BackColor = Color.FromArgb(10, 15, 35);
                                        if (!casillaAcertada[f, c])
                                        {
                                            puntuacion += 10;
                                            lblPuntuacion.Text = $"Puntuación: {puntuacion}";
                                            casillaAcertada[f, c] = true;
                                        }
                                        ultimoNumeroIncorrecto[f, c] = 0; // Borra el registro de error
                                    }
                                    else
                                    {
                                        cajas[f, c].BackColor = Color.LightCoral;
                                        if (numero != ultimoNumeroIncorrecto[f, c])
                                        {
                                            puntuacion -= 5;
                                            lblPuntuacion.Text = $"Puntuación: {puntuacion}";
                                            errores++;
                                            lblContadorErrores.Text = $"Errores: {errores}/{maxErrores}";
                                            ultimoNumeroIncorrecto[f, c] = numero; // Guarda el nuevo error
                                        }
                                        casillaAcertada[f, c] = false;
                                        if (errores >= maxErrores && !juegoTerminado)
                                        {
                                            juegoTerminado = true;
                                            timer1.Stop();
                                            Form7 VentanaPerdiste = new Form7();
                                            VentanaPerdiste.Show();
                                            this.Hide();
                                        }
                                    }
                                    VerificarGanador();
                                }
                                else
                                {
                                    cajas[f, c].BackColor = Color.LightCoral;
                                    if (numero != ultimoNumeroIncorrecto[f, c])
                                    {
                                        puntuacion -= 5;
                                        lblPuntuacion.Text = $"Puntuación: {puntuacion}";
                                        errores++;
                                        lblContadorErrores.Text = $"Errores: {errores}/{maxErrores}";
                                        ultimoNumeroIncorrecto[f, c] = numero;
                                    }
                                    casillaAcertada[f, c] = false;
                                    if (errores >= maxErrores && !juegoTerminado)
                                    {
                                        juegoTerminado = true;
                                        timer1.Stop();
                                        Form7 VentanaPerdiste = new Form7();
                                        VentanaPerdiste.Show();
                                        this.Hide();
                                    }
                                }
                            }
                            else
                            {
                                tableroJuego[f, c] = 0;
                                cajas[f, c].BackColor = Color.FromArgb(10, 15, 35);
                                ultimoNumeroIncorrecto[f, c] = 0; // Borra el registro de error
                            }
                        }
                    };
                }
            }

        }

        private void VerificarGanador() // Verifica si el tablero está completo y correcto
        {
            for (int fila = 0; fila < 9; fila++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (tableroJuego[fila, col] == 0) return; // Si hay hueco, no gana
                    if (tableroJuego[fila, col] != tableroResuelto[fila, col]) return; // Si no coincide con la solución, no gana
                }
            }

            Form6 VentanaFelicidades = new Form6(this); // Crea ventana de felicitaciones y le pasa la instancia de Form2
            VentanaFelicidades.Show(); // Muestra la ventana
            this.Hide(); // Oculta el formulario actual
        }

        private int[,] GenerarTableroResueltoAleatorio() // Genera una solución aleatoria para el Sudoku
        {
            int[,] tablero = new int[9, 9]; // Crea matriz vacía
            LlenarTablero(tablero, 0, 0); // Llena la matriz con una solución válida
            return tablero; // Devuelve la solución
        }

        private bool LlenarTablero(int[,] tablero, int fila, int col) // Algoritmo recursivo para llenar el tablero
        {
            if (fila == 9) return true; // Si terminó todas las filas, está completo
            if (col == 9) return LlenarTablero(tablero, fila + 1, 0); // Pasa a la siguiente fila

            List<int> numeros = Enumerable.Range(1, 9).OrderBy(n => Guid.NewGuid()).ToList(); // Mezcla los números
            foreach (int num in numeros)
            {
                if (EsValido(tablero, fila, col, num)) // Si el número es válido
                {
                    tablero[fila, col] = num; // Lo coloca
                    if (LlenarTablero(tablero, fila, col + 1)) // Llama recursivamente
                        return true;
                    tablero[fila, col] = 0; // Si no funciona, lo quita
                }
            }
            return false; // Si no encuentra solución, retorna falso
        }

        private int ContarSoluciones(int[,] tablero) // Cuenta cuántas soluciones tiene el tablero actual
        {
            int soluciones = 0; // Contador de soluciones
            ResolverYContar(tablero, ref soluciones); // Llama al método recursivo
            return soluciones; // Devuelve el número de soluciones
        }

        private bool ResolverYContar(int[,] tablero, ref int soluciones, int fila = 0, int col = 0) // Algoritmo recursivo para contar soluciones posibles
        {
            if (fila == 9)
            {
                soluciones++; // Suma una solución encontrada
                return soluciones > 1; // Si hay más de una, detiene
            }
            if (col == 9)
                return ResolverYContar(tablero, ref soluciones, fila + 1, 0);

            if (tablero[fila, col] != 0)
                return ResolverYContar(tablero, ref soluciones, fila, col + 1);

            for (int num = 1; num <= 9; num++)
            {
                if (EsValido(tablero, fila, col, num))
                {
                    tablero[fila, col] = num;
                    if (ResolverYContar(tablero, ref soluciones, fila, col + 1))
                    {
                        tablero[fila, col] = 0;
                        return true;
                    }
                    tablero[fila, col] = 0;
                }
            }
            return false;
        }

    private void btnReiniciar_Click(object sender, EventArgs e) // Reinicia el tablero y los errores
    {

        for (int fila = 0; fila < 9; fila++)
        {
            for (int col = 0; col < 9; col++)
            {
                if (!cajas[fila, col].ReadOnly) // Solo si la casilla es editable
                {
                    cajas[fila, col].Text = ""; // Borra el texto
                    tableroJuego[fila, col] = 0; // Borra el valor en la matriz
                    cajas[fila, col].BackColor = Color.FromArgb(10, 15, 35); // Restaura color
                }
            }
        }
        lblContadorErrores.Text = $"Errores: 0/{maxErrores}"; // Reinicia errores en la interfaz
        errores = 0; // Reinicia el contador de errores
        juegoTerminado = false; // Permite seguir jugando

          
        }

        public void CargarPartida(int[,] tablero, bool[,] esFija, int erroresGuardados, int[,] solucion) // Carga una partida guardada
        {
            tableroJuego = (int[,])tablero.Clone(); // Copia el tablero guardado
            tableroResuelto = (int[,])solucion.Clone(); // Copia la solución
            errores = erroresGuardados; // Restaura el número de errores guardados
            juegoTerminado = false; // Marca que el juego no ha terminado
            partidaCargada = true; // Marca que se está cargando una partida

            for (int fila = 0; fila < 9; fila++)
            {
                for (int col = 0; col < 9; col++)
                {
                    cajas[fila, col].TextAlign = HorizontalAlignment.Center; // Centra el texto
                    cajas[fila, col].BackColor = Color.FromArgb(10, 15, 35); // Fondo oscuro
                    cajas[fila, col].ForeColor = Color.White; // Texto blanco

                    if (tableroJuego[fila, col] == 0)
                        cajas[fila, col].Text = ""; // Si está vacía, muestra vacío
                    else
                        cajas[fila, col].Text = tableroJuego[fila, col].ToString(); // Muestra el número guardado

                    cajas[fila, col].ReadOnly = esFija[fila, col]; // Configura si es fija o editable

                    if (!cajas[fila, col].ReadOnly && tableroJuego[fila, col] != 0 && tableroJuego[fila, col] != tableroResuelto[fila, col]) // Si el valor es incorrecto
                    {
                        cajas[fila, col].BackColor = Color.LightCoral; // Resalta casilla incorrecta
                    }
                }
            }
        }

        //  Método para guardar la partida actual en un archivo
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string carpetaPartidas = Application.StartupPath + "\\Partidas"; // Carpeta dentro del directorio de la app

                if (!System.IO.Directory.Exists(carpetaPartidas)) // Verifica si la carpeta existe
                    System.IO.Directory.CreateDirectory(carpetaPartidas); // Si no, la crea

                SaveFileDialog saveDialog = new SaveFileDialog(); // Crea un diálogo para seleccionar archivo
                saveDialog.InitialDirectory = carpetaPartidas; // Carpeta inicial
                saveDialog.Filter = "Archivos de texto (*.txt)|*.txt"; // Filtra por archivos de texto
                saveDialog.Title = "Guardar partida de Sudoku"; // Título del diálogo
                saveDialog.FileName = "PartidaSudoku_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt"; // Nombre por defecto

                if (saveDialog.ShowDialog() == DialogResult.OK) // Si el usuario confirma guardar
                {
                    StringBuilder sb = new StringBuilder(); // Creamos contenido del archivo

                    // Guardamos el tablero con valor y si la casilla es fija
                    for (int fila = 0; fila < 9; fila++)
                    {
                        for (int col = 0; col < 9; col++)
                        {
                            string valor = string.IsNullOrEmpty(cajas[fila, col].Text) ? "0" : cajas[fila, col].Text; // Si está vacío, guardamos 0
                            sb.Append(valor + "," + (cajas[fila, col].ReadOnly ? "1" : "0")); // Guardamos valor y flag de fijo
                            if (col < 8) sb.Append(";"); // Separa las columnas con ";"
                        }
                        sb.AppendLine(); // Nueva línea por cada fila
                    }

                    sb.AppendLine("Errores:" + errores); // Guardamos el número de errores

                    // Guardamos la matriz de la solución
                    for (int fila = 0; fila < 9; fila++)
                    {
                        for (int col = 0; col < 9; col++)
                        {
                            sb.Append(tableroResuelto[fila, col]); // Agrega el número de la solución
                            if (col < 8) sb.Append(","); // Separa columnas por ","
                        }
                        sb.AppendLine(); // Nueva línea por cada fila
                    }

                    System.IO.File.WriteAllText(saveDialog.FileName, sb.ToString()); // Escribe el contenido en el archivo
                    MessageBox.Show("¡Partida guardada correctamente en:\n" + saveDialog.FileName + "!", "Guardar partida", MessageBoxButtons.OK, MessageBoxIcon.Information); // Mensaje de confirmación
                }
            }
            catch (Exception ex) // Captura errores
            {
                MessageBox.Show("Error al guardar la partida: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // Mensaje de error
            }
        }

        private void IniciarMusica() // Inicia la música de fondo
        {
            SoundPlayer player = new SoundPlayer("paper.wav.wav"); // Carga el archivo de sonido
            player.PlayLooping(); // Reproduce en bucle
        }

        private void timer1_Tick(object sender, EventArgs e) // Evento del temporizador para actualizar el cronómetro
        {
            segundos++; // Aumenta en 1 cada tick (1 segundo)
            labelCronometro.Text = segundos.ToString(); // Muestra el valor en el Label
            int minutos = segundos / 60; // Calcula minutos
            int seg = segundos % 60; // Calcula segundos
            labelCronometro.Text = $"{minutos:D2}:{seg:D2}"; // Muestra en formato mm:ss
        }

        private void lblPuntuacion_Click(object sender, EventArgs e)
        {

        }
    }
}