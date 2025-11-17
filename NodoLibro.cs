using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public class NodoLibro
    {
        public Libro Libro { get; set; }
        public NodoLibro Anterior { get; set; }
        public NodoLibro Siguiente { get; set; }

        public NodoLibro(Libro libro)
        {
            Libro = libro;
        }
    }
}
