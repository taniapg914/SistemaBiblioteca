using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public class NodoPila
    {
        public string Usuario { get; set; }
        public Libro Libro { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public NodoPila Siguiente { get; set; }

        public NodoPila(string usuario, Libro libro)
        {
            Usuario = usuario;
            Libro = libro;
            FechaDevolucion = DateTime.Now;
        }
    }

  
}
