using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public class PilaDevoluciones
    {
      
            private NodoPila tope;
            public int Count { get; private set; }

            public void Push(string usuario, Libro libro)
            {
                NodoPila nuevoNodo = new NodoPila(usuario, libro);
                nuevoNodo.Siguiente = tope;
                tope = nuevoNodo;
                Count++;
            }

            public (string usuario, Libro libro, DateTime fecha) Pop()
            {
                if (tope == null)
                    throw new InvalidOperationException("La pila está vacía");

                var resultado = (tope.Usuario, tope.Libro, tope.FechaDevolucion);
                tope = tope.Siguiente;
                Count--;
                return resultado;
            }

            public bool EstaVacia()
            {
                return tope == null;
            }

            public List<(string usuario, Libro libro, DateTime fecha)> ObtenerTodos()
            {
                List<(string, Libro, DateTime)> historial = new List<(string, Libro, DateTime)>();
                NodoPila actual = tope;

                while (actual != null)
                {
                    historial.Add((actual.Usuario, actual.Libro, actual.FechaDevolucion));
                    actual = actual.Siguiente;
                }

                return historial;
            }
        }
    }

