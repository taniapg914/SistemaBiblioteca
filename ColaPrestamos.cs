using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public class ColaPrestamos
    {
        private NodoCola frente;
        private NodoCola final;
        public int Count { get; private set; }

        public void Encolar(string usuario, Libro libro)
        {
            NodoCola nuevoNodo = new NodoCola(usuario, libro);

            if (final == null)
            {
                frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                final.Siguiente = nuevoNodo;
                final = nuevoNodo;
            }
            Count++;
        }

        public (string usuario, Libro libro) Desencolar()
        {
            if (frente == null)
                throw new InvalidOperationException("La cola está vacía");

            var resultado = (frente.Usuario, frente.Libro);
            frente = frente.Siguiente;

            if (frente == null)
                final = null;

            Count--;
            return resultado;
        }

        public bool EstaVacia()
        {
            return frente == null;
        }
    }
}
