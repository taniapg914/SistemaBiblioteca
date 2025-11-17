using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public class Libro
    {
        public string ISBN { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int AnioPublicacion { get; set; }
        public bool Disponible { get; set; } = true;

        public Libro(string isbn, string titulo, string autor, int anio)
        {
            ISBN = isbn;
            Titulo = titulo;
            Autor = autor;
            AnioPublicacion = anio;
        }

        public override string ToString()
        {
            return $"{Titulo} - {Autor} ({AnioPublicacion})";
        }
    }
}
