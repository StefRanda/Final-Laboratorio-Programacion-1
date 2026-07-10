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
    public partial class frmEstadísticadeVisualizacionesPorGenero : Form
    {
        public frmEstadísticadeVisualizacionesPorGenero()
        {
            InitializeComponent();
        }

        private void cmdListar_Click(object sender, EventArgs e)
        {
            Grilla.Rows.Clear();
            for (int g=0; g<DatosPublicos.IND; g++)
            {
                Decimal totalGenero = 0;
                Int32 MaximoVisualizaciones = -1;
                Int32 MinimoVisualizaciones = 101;
                string MesMaximoVisualizaciones = "";
                string MesMinimoVisualizaciones = "";
                for (int m = 0; m < DatosPublicos.Meses.Length; m++)
                {
                    Int32 visualizacionesActual = DatosPublicos.Visualizaciones[g, m];
                    totalGenero += visualizacionesActual;
                    if (visualizacionesActual > MaximoVisualizaciones)
                    {
                        MaximoVisualizaciones = visualizacionesActual;
                        MesMaximoVisualizaciones = DatosPublicos.Meses[m];
                    }
                    if (visualizacionesActual < MinimoVisualizaciones)
                    {
                        MinimoVisualizaciones = visualizacionesActual;
                        MesMinimoVisualizaciones = DatosPublicos.Meses[m];
                    }
                }
                Decimal promedioGenero = totalGenero / DatosPublicos.Meses.Length;
                Grilla.Rows.Add(DatosPublicos.Generos[g].Nombre, totalGenero, promedioGenero.ToString("0.00"), MesMaximoVisualizaciones, MesMinimoVisualizaciones);
            }
        }
    }
}
