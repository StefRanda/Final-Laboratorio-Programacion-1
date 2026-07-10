namespace TrabajoPracticoFinal_1
{
    partial class frmConsultadeDatosdeunGenero
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbGeneros = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmdConsultar = new System.Windows.Forms.Button();
            this.lblCodGenero = new System.Windows.Forms.Label();
            this.lblDescGenero = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblDescGenero);
            this.groupBox1.Controls.Add(this.lblCodGenero);
            this.groupBox1.Controls.Add(this.cmdConsultar);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cmbGeneros);
            this.groupBox1.Location = new System.Drawing.Point(16, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(556, 405);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Consulta";
            // 
            // cmbGeneros
            // 
            this.cmbGeneros.FormattingEnabled = true;
            this.cmbGeneros.Location = new System.Drawing.Point(281, 38);
            this.cmbGeneros.Name = "cmbGeneros";
            this.cmbGeneros.Size = new System.Drawing.Size(248, 24);
            this.cmbGeneros.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 98);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = " Código del género";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nombres de los géneros";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(235, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = " Descripción del género seleccionado";
            // 
            // cmdConsultar
            // 
            this.cmdConsultar.Location = new System.Drawing.Point(208, 342);
            this.cmdConsultar.Name = "cmdConsultar";
            this.cmdConsultar.Size = new System.Drawing.Size(138, 50);
            this.cmdConsultar.TabIndex = 6;
            this.cmdConsultar.Text = "Consultar";
            this.cmdConsultar.UseVisualStyleBackColor = true;
            this.cmdConsultar.Click += new System.EventHandler(this.cmdConsultar_Click);
            // 
            // lblCodGenero
            // 
            this.lblCodGenero.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblCodGenero.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lblCodGenero.Location = new System.Drawing.Point(281, 92);
            this.lblCodGenero.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCodGenero.Name = "lblCodGenero";
            this.lblCodGenero.Size = new System.Drawing.Size(248, 28);
            this.lblCodGenero.TabIndex = 15;
            this.lblCodGenero.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDescGenero
            // 
            this.lblDescGenero.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblDescGenero.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lblDescGenero.Location = new System.Drawing.Point(20, 187);
            this.lblDescGenero.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDescGenero.Name = "lblDescGenero";
            this.lblDescGenero.Size = new System.Drawing.Size(509, 133);
            this.lblDescGenero.TabIndex = 16;
            this.lblDescGenero.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // frmConsultadeDatosdeunGenero
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(590, 429);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmConsultadeDatosdeunGenero";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Consulta de Datos de un Genero";
            this.Load += new System.EventHandler(this.frmConsultadeDatosdeunGenero_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblDescGenero;
        private System.Windows.Forms.Label lblCodGenero;
        private System.Windows.Forms.Button cmdConsultar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbGeneros;
    }
}