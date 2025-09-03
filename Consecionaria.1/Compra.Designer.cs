namespace Consecionaria._1
{
    partial class Compra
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            ID = new Label();
            nombre = new Label();
            Apellido = new Label();
            Direccion = new Label();
            Telefono = new Label();
            label6 = new Label();
            Comprar = new Button();
            cancelar = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(258, 282);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(208, 27);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(258, 52);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(208, 27);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(258, 221);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(208, 27);
            textBox3.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(258, 163);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(208, 27);
            textBox4.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(258, 105);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(208, 27);
            textBox5.TabIndex = 4;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(258, 349);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(208, 27);
            textBox6.TabIndex = 5;
            // 
            // ID
            // 
            ID.AutoSize = true;
            ID.Location = new Point(177, 55);
            ID.Name = "ID";
            ID.Size = new Size(55, 20);
            ID.TabIndex = 6;
            ID.Text = "Cedula";
            // 
            // nombre
            // 
            nombre.AutoSize = true;
            nombre.Location = new Point(177, 108);
            nombre.Name = "nombre";
            nombre.Size = new Size(64, 20);
            nombre.TabIndex = 7;
            nombre.Text = "Nombre";
            nombre.Click += label2_Click;
            // 
            // Apellido
            // 
            Apellido.AutoSize = true;
            Apellido.Location = new Point(177, 170);
            Apellido.Name = "Apellido";
            Apellido.Size = new Size(66, 20);
            Apellido.TabIndex = 8;
            Apellido.Text = "Apellido";
            // 
            // Direccion
            // 
            Direccion.AutoSize = true;
            Direccion.Location = new Point(177, 228);
            Direccion.Name = "Direccion";
            Direccion.Size = new Size(72, 20);
            Direccion.TabIndex = 9;
            Direccion.Text = "Direccion";
            // 
            // Telefono
            // 
            Telefono.AutoSize = true;
            Telefono.Location = new Point(177, 289);
            Telefono.Name = "Telefono";
            Telefono.Size = new Size(67, 20);
            Telefono.TabIndex = 10;
            Telefono.Text = "Telefono";
            Telefono.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(182, 356);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 11;
            label6.Text = "label6";
            // 
            // Comprar
            // 
            Comprar.Location = new Point(594, 161);
            Comprar.Name = "Comprar";
            Comprar.Size = new Size(94, 29);
            Comprar.TabIndex = 12;
            Comprar.Text = "Comprar";
            Comprar.UseVisualStyleBackColor = true;
            // 
            // cancelar
            // 
            cancelar.Location = new Point(594, 219);
            cancelar.Name = "cancelar";
            cancelar.Size = new Size(94, 29);
            cancelar.TabIndex = 13;
            cancelar.Text = "Cancelar";
            cancelar.UseVisualStyleBackColor = true;
            // 
            // Compra
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cancelar);
            Controls.Add(Comprar);
            Controls.Add(label6);
            Controls.Add(Telefono);
            Controls.Add(Direccion);
            Controls.Add(Apellido);
            Controls.Add(nombre);
            Controls.Add(ID);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Compra";
            Text = "Compra";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private Label ID;
        private Label nombre;
        private Label Apellido;
        private Label Direccion;
        private Label Telefono;
        private Label label6;
        private Button Comprar;
        private Button cancelar;
    }
}