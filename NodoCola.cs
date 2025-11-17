using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public class NodoCola
    {
        public string Usuario { get; set; }
        public Libro Libro { get; set; }
        public NodoCola Siguiente { get; set; }

        public NodoCola(string usuario, Libro libro)
        {
            Usuario = usuario;
            Libro = libro;
        }
    }

   
}
