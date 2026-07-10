using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrabajoPracticoFinal_1
{
    public partial class frmAgregarNuevoGenero : Form
    {
        public frmAgregarNuevoGenero()
        {
            InitializeComponent();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (DatosPublicos.IND < 10)
            {
                DatosPublicos.Generos[DatosPublicos.IND].Codigo = int.Parse(txtCodigo.Text);
                DatosPublicos.Generos[DatosPublicos.IND].Nombre = txtNombre.Text;
                DatosPublicos.Generos[DatosPublicos.IND].Descripcion = txtDescripcion.Text;
                DatosPublicos.IND++;
                MessageBox.Show("Género agregado correctamente.");
                // Limpiar los campos de texto después de agregar el género
                txtCodigo.Clear();
                txtNombre.Clear();
                txtDescripcion.Clear();
            }
            else
            {
                MessageBox.Show("Se ha alcanzado el límite máximo de géneros (10).");
            }
         
        }

        private void ControlBoton ()
        {
            if (txtCodigo.Text == "" || txtNombre.Text == "" || txtDescripcion.Text == "")
            {
                btnCargar.Enabled = false;
            }
            else
            {
                btnCargar.Enabled = true;
            }
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {
            ControlBoton ();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            ControlBoton();
        }

        private void txtDescripcion_TextChanged(object sender, EventArgs e)
        {
            ControlBoton();
        }
    }
}
