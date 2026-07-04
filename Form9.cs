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
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            // Limpiar la lista antes de llenarla
            listView1.Items.Clear();

            string rutaRanking = Application.StartupPath + "\\ranking.txt";
            if (System.IO.File.Exists(rutaRanking))
            {
                var lineas = System.IO.File.ReadAllLines(rutaRanking);
                var ranking = lineas
                    .Select(l => l.Split(','))
                    .Where(arr => arr.Length == 2)
                    .Select(arr => new { Nombre = arr[0], Puntos = int.Parse(arr[1]) })
                    .OrderByDescending(x => x.Puntos)
                    .ToList();

                foreach (var item in ranking)
                {
                    ListViewItem lvi = new ListViewItem(item.Nombre);
                    lvi.SubItems.Add(item.Puntos.ToString());
                    listView1.Items.Add(lvi);
                }
            }

            // Si también quieres mostrar la lista en memoria (opcional)
            var rankingOrdenado = Ranking.ListaPuntuaciones.OrderByDescending(p => p.Puntos);

            foreach (var p in rankingOrdenado)
            {
                ListViewItem item = new ListViewItem(p.Nombre);
                item.SubItems.Add(p.Puntos.ToString());
                listView1.Items.Add(item);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 INICIO = new Form1(); // Crea una instancia de Form4 (COMO JUGAR)
            INICIO.Show(); // Muestra el formulario de las instrucciones de como jugar
            this.Hide(); // Oculta el formulario actual (Form1)
        }
    }
}
