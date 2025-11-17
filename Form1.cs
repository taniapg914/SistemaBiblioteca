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
    public partial class Form1 : Form
    {
        private ListaDoblementeEnlazada listaBiblioteca;
        private ColaPrestamos colaPrestamos;
        private PilaDevoluciones pilaDevoluciones;
       

        public Form1()
        {
            InitializeComponent();
            
            listaBiblioteca = new ListaDoblementeEnlazada();
            colaPrestamos = new ColaPrestamos();
            pilaDevoluciones = new PilaDevoluciones();
            

            // Agregar algunos libros de ejemplo
            AgregarLibrosEjemplo();
        }
        private void AgregarLibrosEjemplo()
        {
            listaBiblioteca.Agregar(new Libro("001", "Cien años de soledad", "Gabriel García Márquez", 1967));
            listaBiblioteca.Agregar(new Libro("002", "1984", "George Orwell", 1949));
            listaBiblioteca.Agregar(new Libro("003", "Don Quijote", "Miguel de Cervantes", 1605));
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRegistrarLibro_Click(object sender, EventArgs e)
        {
            using (var form = new FormRegistrarLibro())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    listaBiblioteca.Agregar(form.LibroRegistrado);
                    MessageBox.Show("Libro registrado exitosamente");
                }
            }
        }

        private void btnMostrarLibros_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = listaBiblioteca.ObtenerTodos();
            lblTitulo.Text = "Todos los Libros Registrados";
        }

        private void btnBuscarLibro_Click(object sender, EventArgs e)
        {
            using (var form = new FormBuscarLibro())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var resultados = form.RealizarBusqueda(listaBiblioteca);
                    dataGridView1.DataSource = resultados;
                    lblTitulo.Text = $"Resultados de búsqueda: {resultados.Count} encontrados";
                }
            }
        }

        private void btnOrdenarLibros_Click(object sender, EventArgs e)
        {
            using (var form = new FormOrdenarLibros())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var librosOrdenados = form.OrdenarLibros(listaBiblioteca.ObtenerTodos());
                    dataGridView1.DataSource = librosOrdenados;
                    lblTitulo.Text = "Libros Ordenados";
                }
            }
        }

        private void btnSolicitarPrestamo_Click(object sender, EventArgs e)
        {
            using (var form = new FormSolicitarPrestamo())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var libro = listaBiblioteca.BuscarPorTitulo(form.TituloLibro);
                    if (libro != null && libro.Disponible)
                    {
                        colaPrestamos.Encolar(form.Usuario, libro);
                        libro.Disponible = false;
                        MessageBox.Show("Préstamo solicitado y agregado a la cola");
                    }
                    else
                    {
                        MessageBox.Show("Libro no disponible");
                    }
                }
            }
        }

        private void btnRegistrarDevolucion_Click(object sender, EventArgs e)
        {
            if (!colaPrestamos.EstaVacia())
            {
                var prestamo = colaPrestamos.Desencolar();
                prestamo.libro.Disponible = true;
                pilaDevoluciones.Push(prestamo.usuario, prestamo.libro);
                MessageBox.Show($"Devolución registrada: {prestamo.libro.Titulo}");
            }
            else
            {
                MessageBox.Show("No hay préstamos pendientes");
            }
        }

        private void btnMostrarHistorial_Click(object sender, EventArgs e)
        {
            try
            {
                if (pilaDevoluciones.Count == 0)
                {
                    dataGridView1.DataSource = null;
                    lblTitulo.Text = "No hay devoluciones en el historial";
                    return;
                }

                var historial = pilaDevoluciones.ObtenerTodos();

                var datosParaMostrar = new List<object>();
                foreach (var h in historial)
                {
                    datosParaMostrar.Add(new
                    {
                        Usuario = h.usuario,
                        LibroTitulo = h.libro.Titulo,
                        Autor = h.libro.Autor,
                        FechaDevolucion = h.fecha.ToString("dd/MM/yyyy HH:mm")
                    });
                }

                dataGridView1.DataSource = datosParaMostrar;
                lblTitulo.Text = $"Historial de Devoluciones ({pilaDevoluciones.Count} registros)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
