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
    public partial class frmVisualizacionesDeunMes : Form
    {
        public frmVisualizacionesDeunMes()
        {
            InitializeComponent();
        }

        private void frmVisualizacionesDeunMes_Load(object sender, EventArgs e)
        {
            cmbMeses.Items.Clear();
            for (int i = 0; i < 12; i++)
            {

                cmbMeses.Items.Add(DatosPublicos.Meses[i]);
            }
            cmbMeses.SelectedIndex = -1;
        }

        private void cmdListar_Click(object sender, EventArgs e)
        {
            Int32 F = cmbMeses.SelectedIndex;
            Grilla.Rows.Clear();
            Decimal Total = 0;
            Decimal Maximo = 0;
            Decimal Minimo = 0;

            for (int c=0; c < DatosPublicos.IND; c++)
            {
                Int32 Visualizaciones = DatosPublicos.Visualizaciones[c, F];
                Grilla.Rows.Add(DatosPublicos.Generos[c].Nombre, Visualizaciones);
                Total += Visualizaciones;
                              
                    if (Visualizaciones > Maximo)
                    {
                        Maximo = Visualizaciones;
                    }
                    if (Minimo == 0 || Visualizaciones < Minimo)
                    {
                        Minimo = Visualizaciones;
                    }
            }
            lblPromedio.Text = (Total / DatosPublicos.IND).ToString("0.00");
            lblMin.Text = Minimo.ToString();
            lblMax.Text = Maximo.ToString();
            lblCantTot.Text = Total.ToString();
        }
    }
}
