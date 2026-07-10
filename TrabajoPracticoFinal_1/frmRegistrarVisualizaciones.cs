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
    public partial class frmRegistrarVisualizaciones : Form
    {
        public frmRegistrarVisualizaciones()
        {
            InitializeComponent();
        }

        private void frmRegistrarVisualizaciones_Load(object sender, EventArgs e)
        {
            cmbGeneros.Items.Clear();
            for (int i = 0; i < 10; i++)
            {

                cmbGeneros.Items.Add(DatosPublicos.Generos[i].Nombre);
            }
            cmbGeneros.SelectedIndex = -1;

            cmbMeses.Items.Clear();
            for(int i = 0;i < 12;i++) {

                cmbMeses.Items.Add(DatosPublicos.Meses[i]);
            }
            cmbMeses.SelectedIndex = -1;
        }

        private void cmdCargar_Click(object sender, EventArgs e)
        {
            Int32 F = cmbGeneros.SelectedIndex;
            Int32 C = cmbMeses.SelectedIndex;
            DatosPublicos.Visualizaciones[F, C] += Convert.ToInt32(txtVisualizaciones.Text);
            cmbGeneros.SelectedIndex = -1;
            cmbMeses.SelectedIndex = -1;
            txtVisualizaciones.Clear();
            MessageBox.Show("Se han registrado las visualizaciones correctamente");
        }

        private void ControlBoton()
        {
            if (cmbGeneros.Text == "" || cmbMeses.Text == "" || txtVisualizaciones.Text == "")
            {
                cmdCargar.Enabled = false;
            }
            else
            {
                cmdCargar.Enabled = true;
            }
        }

        private void cmbGeneros_SelectedIndexChanged(object sender, EventArgs e)
        {
            ControlBoton();
        }

        private void cmbMeses_SelectedIndexChanged(object sender, EventArgs e)
        {
            ControlBoton();
        }

        private void txtVisualizaciones_TextChanged(object sender, EventArgs e)
        {
            ControlBoton();
        }
    }
}
