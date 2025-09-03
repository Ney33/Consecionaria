namespace Consecionaria._1
{
    partial class Autos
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
            label1 = new Label();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Modelo = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Color = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            btoCompra = new Button();
            salir = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 377);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 0;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(207, 39);
            label2.Name = "label2";
            label2.Size = new Size(344, 20);
            label2.TabIndex = 1;
            label2.Text = "puedes Consultar todos los modelos que tenemos ";
            label2.Click += label2_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, Modelo, Marca, Color, Precio });
            dataGridView1.Location = new Point(46, 110);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(680, 188);
            dataGridView1.TabIndex = 2;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.ReadOnly = true;
            ID.Width = 125;
            // 
            // Modelo
            // 
            Modelo.HeaderText = "Modelo";
            Modelo.MinimumWidth = 6;
            Modelo.Name = "Modelo";
            Modelo.ReadOnly = true;
            Modelo.Width = 125;
            // 
            // Marca
            // 
            Marca.HeaderText = "Marca";
            Marca.MinimumWidth = 6;
            Marca.Name = "Marca";
            Marca.ReadOnly = true;
            Marca.Width = 125;
            // 
            // Color
            // 
            Color.HeaderText = "Color";
            Color.MinimumWidth = 6;
            Color.Name = "Color";
            Color.ReadOnly = true;
            Color.Width = 125;
            // 
            // Precio
            // 
            Precio.HeaderText = "Precio";
            Precio.MinimumWidth = 6;
            Precio.Name = "Precio";
            Precio.ReadOnly = true;
            Precio.Width = 125;
            // 
            // btoCompra
            // 
            btoCompra.Location = new Point(240, 368);
            btoCompra.Name = "btoCompra";
            btoCompra.Size = new Size(94, 29);
            btoCompra.TabIndex = 3;
            btoCompra.Text = "Comprar";
            btoCompra.UseVisualStyleBackColor = true;
            btoCompra.Click += btoCompra_Click;
            // 
            // salir
            // 
            salir.Location = new Point(389, 368);
            salir.Name = "salir";
            salir.Size = new Size(94, 29);
            salir.TabIndex = 4;
            salir.Text = "Salir";
            salir.UseVisualStyleBackColor = true;
            salir.Click += salir_Click;
            // 
            // Autos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(salir);
            Controls.Add(btoCompra);
            Controls.Add(dataGridView1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Autos";
            Text = "Autos";
            Load += Autos_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Modelo;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Color;
        private DataGridViewTextBoxColumn Precio;
        private Button btoCompra;
        private Button salir;
    }
}