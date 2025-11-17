using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public class ListaDoblementeEnlazada
    {
        private NodoLibro cabeza;
        private NodoLibro cola;
        public int Count { get; private set; }

        public void Agregar(Libro libro)
        {
            NodoLibro nuevoNodo = new NodoLibro(libro);

            if (cabeza == null)
            {
                cabeza = nuevoNodo;
                cola = nuevoNodo;
            }
            else
            {
                cola.Siguiente = nuevoNodo;
                nuevoNodo.Anterior = cola;
                cola = nuevoNodo;
            }
            Count++;
        }

        public List<Libro> ObtenerTodos()
        {
            List<Libro> libros = new List<Libro>();
            NodoLibro actual = cabeza;

            while (actual != null)
            {
                libros.Add(actual.Libro);
                actual = actual.Siguiente;
            }

            return libros;
        }

        public Libro BuscarPorTitulo(string titulo)
        {
            NodoLibro actual = cabeza;

            while (actual != null)
            {
                if (actual.Libro.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase))
                    return actual.Libro;
                actual = actual.Siguiente;
            }

            return null;
        }

        public List<Libro> BuscarPorAutor(string autor)
        {
            List<Libro> resultados = new List<Libro>();
            NodoLibro actual = cabeza;

            while (actual != null)
            {
                if (actual.Libro.Autor.Equals(autor, StringComparison.OrdinalIgnoreCase))
                    resultados.Add(actual.Libro);
                actual = actual.Siguiente;
            }

            return resultados;
        }
    }
}
