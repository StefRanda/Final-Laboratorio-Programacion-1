namespace TrabajoPracticoFinal_1
{
    partial class frmMovieInsight
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMovieInsight));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.sistemaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.acercaDeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cargaAutomáticaDeDatosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.génerosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarNuevoGéneroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listadoGeneralDeGénerosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaDeDatosDeUnGéneroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.visualizacionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registrarVisualizaciónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaDeVisualizacionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.visualizacionesDeUnMesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.visualizacionesDeUnGéneroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.estadísticaDeVisualizacionesPorMesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.estadísticaDeVisualizacionesPorGéneroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sistemaToolStripMenuItem,
            this.génerosToolStripMenuItem,
            this.visualizacionesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // sistemaToolStripMenuItem
            // 
            this.sistemaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.acercaDeToolStripMenuItem,
            this.cargaAutomáticaDeDatosToolStripMenuItem,
            this.toolStripMenuItem1,
            this.salirToolStripMenuItem});
            this.sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            this.sistemaToolStripMenuItem.Size = new System.Drawing.Size(75, 26);
            this.sistemaToolStripMenuItem.Text = "Sistema";
            // 
            // acercaDeToolStripMenuItem
            // 
            this.acercaDeToolStripMenuItem.Name = "acercaDeToolStripMenuItem";
            this.acercaDeToolStripMenuItem.Size = new System.Drawing.Size(283, 26);
            this.acercaDeToolStripMenuItem.Text = "Acerca de…";
            this.acercaDeToolStripMenuItem.Click += new System.EventHandler(this.acercaDeToolStripMenuItem_Click);
            // 
            // cargaAutomáticaDeDatosToolStripMenuItem
            // 
            this.cargaAutomáticaDeDatosToolStripMenuItem.Name = "cargaAutomáticaDeDatosToolStripMenuItem";
            this.cargaAutomáticaDeDatosToolStripMenuItem.Size = new System.Drawing.Size(283, 26);
            this.cargaAutomáticaDeDatosToolStripMenuItem.Text = "Carga automática de datos…";
            this.cargaAutomáticaDeDatosToolStripMenuItem.Click += new System.EventHandler(this.cargaAutomáticaDeDatosToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(280, 6);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(283, 26);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // génerosToolStripMenuItem
            // 
            this.génerosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarNuevoGéneroToolStripMenuItem,
            this.listadoGeneralDeGénerosToolStripMenuItem,
            this.consultaDeDatosDeUnGéneroToolStripMenuItem});
            this.génerosToolStripMenuItem.Name = "génerosToolStripMenuItem";
            this.génerosToolStripMenuItem.Size = new System.Drawing.Size(77, 26);
            this.génerosToolStripMenuItem.Text = "Géneros";
            // 
            // agregarNuevoGéneroToolStripMenuItem
            // 
            this.agregarNuevoGéneroToolStripMenuItem.Name = "agregarNuevoGéneroToolStripMenuItem";
            this.agregarNuevoGéneroToolStripMenuItem.Size = new System.Drawing.Size(317, 26);
            this.agregarNuevoGéneroToolStripMenuItem.Text = "Agregar nuevo género….";
            this.agregarNuevoGéneroToolStripMenuItem.Click += new System.EventHandler(this.agregarNuevoGéneroToolStripMenuItem_Click);
            // 
            // listadoGeneralDeGénerosToolStripMenuItem
            // 
            this.listadoGeneralDeGénerosToolStripMenuItem.Name = "listadoGeneralDeGénerosToolStripMenuItem";
            this.listadoGeneralDeGénerosToolStripMenuItem.Size = new System.Drawing.Size(317, 26);
            this.listadoGeneralDeGénerosToolStripMenuItem.Text = "Listado general de géneros…";
            this.listadoGeneralDeGénerosToolStripMenuItem.Click += new System.EventHandler(this.listadoGeneralDeGénerosToolStripMenuItem_Click);
            // 
            // consultaDeDatosDeUnGéneroToolStripMenuItem
            // 
            this.consultaDeDatosDeUnGéneroToolStripMenuItem.Name = "consultaDeDatosDeUnGéneroToolStripMenuItem";
            this.consultaDeDatosDeUnGéneroToolStripMenuItem.Size = new System.Drawing.Size(317, 26);
            this.consultaDeDatosDeUnGéneroToolStripMenuItem.Text = "Consulta de datos de un género….";
            this.consultaDeDatosDeUnGéneroToolStripMenuItem.Click += new System.EventHandler(this.consultaDeDatosDeUnGéneroToolStripMenuItem_Click);
            // 
            // visualizacionesToolStripMenuItem
            // 
            this.visualizacionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.registrarVisualizaciónToolStripMenuItem,
            this.consultaDeVisualizacionesToolStripMenuItem,
            this.toolStripMenuItem2,
            this.visualizacionesDeUnMesToolStripMenuItem,
            this.visualizacionesDeUnGéneroToolStripMenuItem,
            this.toolStripMenuItem3,
            this.estadísticaDeVisualizacionesPorMesToolStripMenuItem,
            this.estadísticaDeVisualizacionesPorGéneroToolStripMenuItem});
            this.visualizacionesToolStripMenuItem.Name = "visualizacionesToolStripMenuItem";
            this.visualizacionesToolStripMenuItem.Size = new System.Drawing.Size(123, 26);
            this.visualizacionesToolStripMenuItem.Text = "Visualizaciones";
            // 
            // registrarVisualizaciónToolStripMenuItem
            // 
            this.registrarVisualizaciónToolStripMenuItem.Name = "registrarVisualizaciónToolStripMenuItem";
            this.registrarVisualizaciónToolStripMenuItem.Size = new System.Drawing.Size(377, 26);
            this.registrarVisualizaciónToolStripMenuItem.Text = "Registrar visualización….";
            this.registrarVisualizaciónToolStripMenuItem.Click += new System.EventHandler(this.registrarVisualizaciónToolStripMenuItem_Click);
            // 
            // consultaDeVisualizacionesToolStripMenuItem
            // 
            this.consultaDeVisualizacionesToolStripMenuItem.Name = "consultaDeVisualizacionesToolStripMenuItem";
            this.consultaDeVisualizacionesToolStripMenuItem.Size = new System.Drawing.Size(377, 26);
            this.consultaDeVisualizacionesToolStripMenuItem.Text = "Consulta de visualizaciones…";
            this.consultaDeVisualizacionesToolStripMenuItem.Click += new System.EventHandler(this.consultaDeVisualizacionesToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(374, 6);
            // 
            // visualizacionesDeUnMesToolStripMenuItem
            // 
            this.visualizacionesDeUnMesToolStripMenuItem.Name = "visualizacionesDeUnMesToolStripMenuItem";
            this.visualizacionesDeUnMesToolStripMenuItem.Size = new System.Drawing.Size(377, 26);
            this.visualizacionesDeUnMesToolStripMenuItem.Text = "Visualizaciones de un mes…";
            this.visualizacionesDeUnMesToolStripMenuItem.Click += new System.EventHandler(this.visualizacionesDeUnMesToolStripMenuItem_Click);
            // 
            // visualizacionesDeUnGéneroToolStripMenuItem
            // 
            this.visualizacionesDeUnGéneroToolStripMenuItem.Name = "visualizacionesDeUnGéneroToolStripMenuItem";
            this.visualizacionesDeUnGéneroToolStripMenuItem.Size = new System.Drawing.Size(377, 26);
            this.visualizacionesDeUnGéneroToolStripMenuItem.Text = "Visualizaciones de un género….";
            this.visualizacionesDeUnGéneroToolStripMenuItem.Click += new System.EventHandler(this.visualizacionesDeUnGéneroToolStripMenuItem_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(374, 6);
            // 
            // estadísticaDeVisualizacionesPorMesToolStripMenuItem
            // 
            this.estadísticaDeVisualizacionesPorMesToolStripMenuItem.Name = "estadísticaDeVisualizacionesPorMesToolStripMenuItem";
            this.estadísticaDeVisualizacionesPorMesToolStripMenuItem.Size = new System.Drawing.Size(377, 26);
            this.estadísticaDeVisualizacionesPorMesToolStripMenuItem.Text = "Estadística de visualizaciones por mes…";
            this.estadísticaDeVisualizacionesPorMesToolStripMenuItem.Click += new System.EventHandler(this.estadísticaDeVisualizacionesPorMesToolStripMenuItem_Click);
            // 
            // estadísticaDeVisualizacionesPorGéneroToolStripMenuItem
            // 
            this.estadísticaDeVisualizacionesPorGéneroToolStripMenuItem.Name = "estadísticaDeVisualizacionesPorGéneroToolStripMenuItem";
            this.estadísticaDeVisualizacionesPorGéneroToolStripMenuItem.Size = new System.Drawing.Size(377, 26);
            this.estadísticaDeVisualizacionesPorGéneroToolStripMenuItem.Text = "Estadística de visualizaciones por género….";
            this.estadísticaDeVisualizacionesPorGéneroToolStripMenuItem.Click += new System.EventHandler(this.estadísticaDeVisualizacionesPorGéneroToolStripMenuItem_Click);
            // 
            // frmMovieInsight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMovieInsight";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Movie Insight";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem sistemaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem acercaDeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cargaAutomáticaDeDatosToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem génerosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarNuevoGéneroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listadoGeneralDeGénerosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaDeDatosDeUnGéneroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem visualizacionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registrarVisualizaciónToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaDeVisualizacionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem visualizacionesDeUnMesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem visualizacionesDeUnGéneroToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem estadísticaDeVisualizacionesPorMesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem estadísticaDeVisualizacionesPorGéneroToolStripMenuItem;
    }
}

