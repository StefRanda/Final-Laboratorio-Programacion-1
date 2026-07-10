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
    public partial class frmVisualizacionesDeunGenero : Form
    {
        public frmVisualizacionesDeunGenero()
        {
            InitializeComponent();
        }

        private void frmVisualizacionesDeunGenero_Load(object sender, EventArgs e)
        {
            cmbGeneros.Items.Clear();
            for (int i = 0; i < 10; i++)
            {

                cmbGeneros.Items.Add(DatosPublicos.Generos[i].Nombre);
            }
            cmbGeneros.SelectedIndex = -1;
        }

        private void cmdListar_Click(object sender, EventArgs e)
        {
            Int32 c = cmbGeneros.SelectedIndex;
            Grilla.Rows.Clear();
            Decimal Total = 0;
            Decimal Maximo = 0;
            Decimal Minimo = 0;

            for (int F = 0; F < DatosPublicos.Meses.Length; F++)
            {
                Int32 Visualizaciones = DatosPublicos.Visualizaciones[c, F];
                Grilla.Rows.Add(DatosPublicos.Meses[F], Visualizaciones);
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
            lblPromedio.Text = (Total / DatosPublicos.Meses.Length).ToString("0.00");
            lblMin.Text = Minimo.ToString();
            lblMax.Text = Maximo.ToString();
            lblCantTot.Text = Total.ToString();
        }
    }
}
