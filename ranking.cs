using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_de_sudku
{

    public class Puntuacion
    {
        public string Nombre { get; set; }
        public int Puntos { get; set; }
    }

    public static class Ranking
    {
        public static List<Puntuacion> ListaPuntuaciones { get; set; } = new List<Puntuacion>();
    }
    internal class ranking
    {
    }
}
