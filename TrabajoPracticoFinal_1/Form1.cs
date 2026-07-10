using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrabajoPracticoFinal_1
{
    public partial class frmMovieInsight : Form
    {
        public frmMovieInsight()
        {
            InitializeComponent();
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAcercaDe Ventana = new frmAcercaDe();
            Ventana.ShowDialog();
        }

        private void cargaAutomáticaDeDatosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DatosPublicos.IND = 10;
            DatosPublicos.Generos[0].Codigo = 1;
            DatosPublicos.Generos[0].Nombre = "Acción";
            DatosPublicos.Generos[0].Descripcion = " Películas llenas de emocionantes escenas de persecuciones, combates y situaciones de riesgo.";

            DatosPublicos.Generos[1].Codigo = 2;
            DatosPublicos.Generos[1].Nombre = "Comedia";
            DatosPublicos.Generos[1].Descripcion = "Películas diseñadas para hacer reír al público con situaciones cómicas y humor.";

            DatosPublicos.Generos[2].Codigo = 3;
            DatosPublicos.Generos[2].Nombre = "Drama";
            DatosPublicos.Generos[2].Descripcion = "Historias centradas en el desarrollo emocional de los personajes, a menudo explorando situaciones intensas.";

            DatosPublicos.Generos[3].Codigo = 4;
            DatosPublicos.Generos[3].Nombre = "Ciencia Ficción";
            DatosPublicos.Generos[3].Descripcion = "Películas que presentan elementos de ciencia avanzada, tecnología futurista y conceptos imaginativos.";

            DatosPublicos.Generos[4].Codigo = 5;
            DatosPublicos.Generos[4].Nombre = "Románticas";
            DatosPublicos.Generos[4].Descripcion = "Historias centradas en relaciones amorosas y emociones románticas.";

            DatosPublicos.Generos[5].Codigo = 6;
            DatosPublicos.Generos[5].Nombre = "Terror";
            DatosPublicos.Generos[5].Descripcion = "Películas destinadas a asustar o provocar miedo en la audiencia.";

            DatosPublicos.Generos[6].Codigo = 7;
            DatosPublicos.Generos[6].Nombre = "Fantasía";
            DatosPublicos.Generos[6].Descripcion = "Historias que incluyen elementos mágicos, criaturas extraordinarias y mundos imaginarios.";

            DatosPublicos.Generos[7].Codigo = 8;
            DatosPublicos.Generos[7].Nombre = "Misterio";
            DatosPublicos.Generos[7].Descripcion = "Películas que involucran la resolución de un enigma o crimen.";

            DatosPublicos.Generos[8].Codigo = 9;
            DatosPublicos.Generos[8].Nombre = "Aventura";
            DatosPublicos.Generos[8].Descripcion = "Narrativas emocionantes que siguen a los personajes en viajes y desafíos.";

            DatosPublicos.Generos[9].Codigo = 10;
            DatosPublicos.Generos[9].Nombre = "Animación";
            DatosPublicos.Generos[9].Descripcion = "Películas que utilizan técnicas de animación para contar historias, generalmente dirigidas a un público más joven. ";


            Random Aleatorio = new Random();
            for (int f = 0; f < DatosPublicos.Generos.Length; f++)
            {
                for (int c = 0; c < DatosPublicos.Meses.Length; c++)
                {
                    DatosPublicos.Visualizaciones[f, c] = Aleatorio.Next(0,101);
                }
            }

            MessageBox.Show("Carga automática de datos realizada con éxito");
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void agregarNuevoGéneroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAgregarNuevoGenero Ventana = new frmAgregarNuevoGenero();
            Ventana.ShowDialog();
        }

        private void listadoGeneralDeGénerosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListadoGeneraldeGeneros Ventana = new frmListadoGeneraldeGeneros();
            Ventana.ShowDialog();
        }

        private void consultaDeDatosDeUnGéneroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmConsultadeDatosdeunGenero Ventana = new frmConsultadeDatosdeunGenero();
            Ventana.ShowDialog();
        }

        private void registrarVisualizaciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegistrarVisualizaciones Ventana = new frmRegistrarVisualizaciones();
            Ventana.ShowDialog();
        }

        private void consultaDeVisualizacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmConsultadeVisualizaciones Ventana = new frmConsultadeVisualizaciones();
            Ventana.ShowDialog();
        }

        private void visualizacionesDeUnMesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVisualizacionesDeunMes Ventana = new frmVisualizacionesDeunMes();
            Ventana.ShowDialog();
        }

        private void visualizacionesDeUnGéneroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVisualizacionesDeunGenero Ventana = new frmVisualizacionesDeunGenero();
            Ventana.ShowDialog();
        }

        private void estadísticaDeVisualizacionesPorMesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEstadísticadeVisualizacionesPorMes Ventana = new frmEstadísticadeVisualizacionesPorMes();
            Ventana.ShowDialog();

        }

        private void estadísticaDeVisualizacionesPorGéneroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEstadísticadeVisualizacionesPorGenero Ventana = new frmEstadísticadeVisualizacionesPorGenero();
            Ventana.ShowDialog();
        }
    }
}
