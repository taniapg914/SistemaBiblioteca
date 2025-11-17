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
    public partial class FormBuscarLibro : Form
    {
        public FormBuscarLibro()
        {
            InitializeComponent();
        }

        private void FormBuscarLibro_Load(object sender, EventArgs e)
        {

        }
        public List<Libro> RealizarBusqueda(ListaDoblementeEnlazada biblioteca)
        {
            if (rbTitulo.Checked)
            {
                var libro = biblioteca.BuscarPorTitulo(txtBusqueda.Text);
                return libro != null ? new List<Libro> { libro } : new List<Libro>();
            }
            else
            {
                return biblioteca.BuscarPorAutor(txtBusqueda.Text);
            }
        }

        private void rbTitulo_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtBusqueda.Text))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Ingrese un término de búsqueda");
            }
        }
    }
}
