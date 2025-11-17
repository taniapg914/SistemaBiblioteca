using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaBiblioteca
{
    public partial class FormOrdenarLibros : Form
    {
        public FormOrdenarLibros()
        {
            InitializeComponent();
        }

        private void FormOrdenarLibros_Load(object sender, EventArgs e)
        {

        }

            public List<Libro> OrdenarLibros(List<Libro> libros)
            {
                if (rbTitulo.Checked)
                    return OrdenarPorTitulo(libros);
                else
                    return OrdenarPorAnio(libros);
            }

            private List<Libro> OrdenarPorTitulo(List<Libro> libros)
            {
                // Algoritmo de ordenamiento por inserción
                for (int i = 1; i < libros.Count; i++)
                {
                    Libro clave = libros[i];
                    int j = i - 1;

                    while (j >= 0 && string.Compare(libros[j].Titulo, clave.Titulo) > 0)
                    {
                        libros[j + 1] = libros[j];
                        j--;
                    }
                    libros[j + 1] = clave;
                }
                return libros;
            }

            private List<Libro> OrdenarPorAnio(List<Libro> libros)
            {
                // Algoritmo de ordenamiento burbuja
                for (int i = 0; i < libros.Count - 1; i++)
                {
                    for (int j = 0; j < libros.Count - i - 1; j++)
                    {
                        if (libros[j].AnioPublicacion > libros[j + 1].AnioPublicacion)
                        {
                            // Intercambiar
                            Libro temp = libros[j];
                            libros[j] = libros[j + 1];
                            libros[j + 1] = temp;
                        }
                    }
                }
                return libros;
            }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
    }

