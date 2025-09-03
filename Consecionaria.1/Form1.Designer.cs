namespace Consecionaria._1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btoAutos = new Button();
            btoRegis = new Button();
            salir = new Button();
            SuspendLayout();
            // 
            // btoAutos
            // 
            btoAutos.Location = new Point(301, 98);
            btoAutos.Name = "btoAutos";
            btoAutos.Size = new Size(158, 34);
            btoAutos.TabIndex = 0;
            btoAutos.Text = "Autos Disponibles";
            btoAutos.UseVisualStyleBackColor = true;
            btoAutos.Click += button1_Click;
            // 
            // btoRegis
            // 
            btoRegis.Location = new Point(301, 164);
            btoRegis.Name = "btoRegis";
            btoRegis.Size = new Size(158, 34);
            btoRegis.TabIndex = 1;
            btoRegis.Text = "Registro de venta";
            btoRegis.UseVisualStyleBackColor = true;
            btoRegis.Click += button2_Click;
            // 
            // salir
            // 
            salir.Location = new Point(301, 238);
            salir.Name = "salir";
            salir.Size = new Size(158, 34);
            salir.TabIndex = 2;
            salir.Text = "Salir";
            salir.UseVisualStyleBackColor = true;
            salir.Click += salir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(salir);
            Controls.Add(btoRegis);
            Controls.Add(btoAutos);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btoAutos;
        private Button btoRegis;
        private Button salir;
    }
}
