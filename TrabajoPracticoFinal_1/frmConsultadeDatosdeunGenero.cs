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
    public partial class frmConsultadeDatosdeunGenero : Form
    {
        public frmConsultadeDatosdeunGenero()
        {
            InitializeComponent();
        }

        private void frmConsultadeDatosdeunGenero_Load(object sender, EventArgs e)
        {
            cmbGeneros.Items.Clear();
            for (int i = 0; i < 10; i++) {

                cmbGeneros.Items.Add(DatosPublicos.Generos[i].Nombre);
            }
            cmbGeneros.SelectedIndex = -1;
        }

        private void cmdConsultar_Click(object sender, EventArgs e)
        {
            Int32 Indice = cmbGeneros.SelectedIndex;
            lblCodGenero.Text = DatosPublicos.Generos[Indice].Codigo.ToString();
            lblDescGenero.Text = DatosPublicos.Generos[Indice].Descripcion;

        }
    }
}
