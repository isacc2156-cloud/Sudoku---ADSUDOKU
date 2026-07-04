namespace Proyecto_de_sudku
{
    partial class Form8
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
            this.btnAceptar = new System.Windows.Forms.Button();
            this.txtPedirNombre = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblpuntuacion = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAceptar
            // 
            this.btnAceptar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAceptar.ForeColor = System.Drawing.Color.Black;
            this.btnAceptar.Location = new System.Drawing.Point(169, 208);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(75, 23);
            this.btnAceptar.TabIndex = 0;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // txtPedirNombre
            // 
            this.txtPedirNombre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.txtPedirNombre.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPedirNombre.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.txtPedirNombre.Location = new System.Drawing.Point(106, 167);
            this.txtPedirNombre.Multiline = true;
            this.txtPedirNombre.Name = "txtPedirNombre";
            this.txtPedirNombre.Size = new System.Drawing.Size(204, 23);
            this.txtPedirNombre.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Yu Gothic UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.label1.Location = new System.Drawing.Point(101, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 30);
            this.label1.TabIndex = 2;
            this.label1.Text = "PUNTUACIÓN TOTAL:";
            // 
            // lblpuntuacion
            // 
            this.lblpuntuacion.AutoSize = true;
            this.lblpuntuacion.BackColor = System.Drawing.Color.Transparent;
            this.lblpuntuacion.Font = new System.Drawing.Font("Yu Gothic UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpuntuacion.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblpuntuacion.Location = new System.Drawing.Point(141, 36);
            this.lblpuntuacion.Name = "lblpuntuacion";
            this.lblpuntuacion.Size = new System.Drawing.Size(134, 30);
            this.lblpuntuacion.TabIndex = 3;
            this.lblpuntuacion.Text = "puntuacioón";
            this.lblpuntuacion.Click += new System.EventHandler(this.lblpuntuacion_Click);
            // 
            // Form8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Proyecto_de_sudku.Properties.Resources.Nombre_do_jugador;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(416, 284);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPedirNombre);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.lblpuntuacion);
            this.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form8";
            this.Text = "Form8";
            this.Load += new System.EventHandler(this.Form8_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.TextBox txtPedirNombre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblpuntuacion;
    }
}