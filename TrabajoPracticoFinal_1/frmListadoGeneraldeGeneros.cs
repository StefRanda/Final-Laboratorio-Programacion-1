using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;

namespace TrabajoPracticoFinal_1
{
    public partial class frmListadoGeneraldeGeneros : Form
    {
        public frmListadoGeneraldeGeneros()
        {
            InitializeComponent();
        }

        private void lblCantGeneros_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmdListar_Click(object sender, EventArgs e)
        {
           
            dgvListado.Rows.Clear();
            for (int i = 0; i < DatosPublicos.IND; i++)
            {
                dgvListado.Rows.Add(DatosPublicos.Generos[i].Codigo, DatosPublicos.Generos[i].Nombre, DatosPublicos.Generos[i].Descripcion);
                                                
            }
            lblCantGeneros.Text = DatosPublicos.IND.ToString();
        }
    }
}
