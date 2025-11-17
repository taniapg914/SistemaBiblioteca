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
    public partial class FormSolicitarPrestamo : Form
    {
        public string Usuario { get; private set; }
        public string TituloLibro { get; private set; }

        public FormSolicitarPrestamo()
        {
            InitializeComponent();
        }

        private void FormSolicitarPrestamo_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtUsuario.Text) &&
           !string.IsNullOrWhiteSpace(txtLibro.Text))
            {
                Usuario = txtUsuario.Text;
                TituloLibro = txtLibro.Text;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Complete todos los campos");
            }
        }
    }
    
}
