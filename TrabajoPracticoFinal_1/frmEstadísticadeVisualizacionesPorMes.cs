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
    public partial class frmEstadísticadeVisualizacionesPorMes : Form
    {
        public frmEstadísticadeVisualizacionesPorMes()
        {
            InitializeComponent();
        }

        private void cmdListar_Click(object sender, EventArgs e)
        {
            Grilla.Rows.Clear();
            for (int m = 0; m < DatosPublicos.Meses.Length; m++)
            {
                Decimal totalMes = 0;
                Int32 MaximoVisualizaciones = -1;
                Int32 MinimoVisualizaciones = 101;

                string GeneroMaximoVisualizaciones = "";
                string GeneroMinimoVisualizaciones = "";

                for (int g =0; g < DatosPublicos.IND; g++)
                {
                    Int32 visualizacionesActual = DatosPublicos.Visualizaciones[g, m];
                    totalMes += visualizacionesActual;

                    if (visualizacionesActual > MaximoVisualizaciones)
                    {
                        MaximoVisualizaciones = visualizacionesActual;
                        GeneroMaximoVisualizaciones = DatosPublicos.Generos[g].Nombre;
                    }
                    if (visualizacionesActual < MinimoVisualizaciones)
                    {
                        MinimoVisualizaciones = visualizacionesActual;
                        GeneroMinimoVisualizaciones = DatosPublicos.Generos[g].Nombre;
                    }
                }

                Decimal promedioMes = totalMes / DatosPublicos.IND;
                Grilla.Rows.Add(DatosPublicos.Meses[m], totalMes, promedioMes.ToString(), GeneroMaximoVisualizaciones, GeneroMinimoVisualizaciones);
            }
        }
    }
}
