namespace Proyecto_de_sudku
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnCargarPartida = new System.Windows.Forms.Button();
            this.btnborrarpartidas = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImage = global::Proyecto_de_sudku.Properties.Resources.Captura_de_pantalla_2025_09_18_121653;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.RoyalBlue;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.button1.Location = new System.Drawing.Point(273, 361);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(55, 45);
            this.button1.TabIndex = 0;
            this.button1.Text = "\r\n\r\n\r\nplay";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.BackgroundImage = global::Proyecto_de_sudku.Properties.Resources.Imagen_de_WhatsApp_2025_09_18_a_las_19_59_18_6a7aaa35;
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.MidnightBlue;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(549, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(34, 38);
            this.button2.TabIndex = 2;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Image = global::Proyecto_de_sudku.Properties.Resources.Gemini_Generated_Image_ypnm7iypnm7iypnm1;
            this.pictureBox1.Location = new System.Drawing.Point(549, 503);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(84, 81);
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // btnCargarPartida
            // 
            this.btnCargarPartida.BackColor = System.Drawing.Color.Transparent;
            this.btnCargarPartida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCargarPartida.Font = new System.Drawing.Font("Segoe UI Emoji", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCargarPartida.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnCargarPartida.Location = new System.Drawing.Point(250, 414);
            this.btnCargarPartida.Name = "btnCargarPartida";
            this.btnCargarPartida.Size = new System.Drawing.Size(105, 28);
            this.btnCargarPartida.TabIndex = 4;
            this.btnCargarPartida.Text = "Cargar partida";
            this.btnCargarPartida.UseVisualStyleBackColor = false;
            this.btnCargarPartida.Click += new System.EventHandler(this.btnCargarPartida_Click);
            // 
            // btnborrarpartidas
            // 
            this.btnborrarpartidas.BackColor = System.Drawing.Color.Transparent;
            this.btnborrarpartidas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnborrarpartidas.Font = new System.Drawing.Font("Segoe UI Emoji", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnborrarpartidas.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnborrarpartidas.Location = new System.Drawing.Point(245, 455);
            this.btnborrarpartidas.Name = "btnborrarpartidas";
            this.btnborrarpartidas.Size = new System.Drawing.Size(114, 27);
            this.btnborrarpartidas.TabIndex = 5;
            this.btnborrarpartidas.Text = "Borrar partidas";
            this.btnborrarpartidas.UseVisualStyleBackColor = false;
            this.btnborrarpartidas.Click += new System.EventHandler(this.btnborrarpartidas_Click);
            // 
            // button3
            // 
            this.button3.BackgroundImage = global::Proyecto_de_sudku.Properties.Resources.Gemini_Generated_Image_3z9c0v3z9c0v3z9c__1_;
            this.button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button3.Location = new System.Drawing.Point(12, 10);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(113, 42);
            this.button3.TabIndex = 6;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RoyalBlue;
            this.BackgroundImage = global::Proyecto_de_sudku.Properties.Resources.Gemini_Generated_Image_6z5msw6z5msw6z5m;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(600, 553);
            this.ControlBox = false;
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnborrarpartidas);
            this.Controls.Add(this.btnCargarPartida);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnCargarPartida;
        private System.Windows.Forms.Button btnborrarpartidas;
        private System.Windows.Forms.Button button3;
    }
}

