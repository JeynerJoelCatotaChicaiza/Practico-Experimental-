namespace AsignacionAsientos_uea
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
            lblTitulo = new Label();
            label1 = new Label();
            txtNombre = new TextBox();
            btnRegistrar = new Button();
            lstAsientos = new ListBox();
            btnConsultar = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(275, 34);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(232, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "ASIGNACIÓN DE ASIENTOS";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 70);
            label1.Name = "label1";
            label1.Size = new Size(82, 25);
            label1.TabIndex = 1;
            label1.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(50, 98);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(700, 31);
            txtNombre.TabIndex = 2;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(330, 152);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(112, 34);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = " Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // lstAsientos
            // 
            lstAsientos.FormattingEnabled = true;
            lstAsientos.Location = new Point(50, 214);
            lstAsientos.Name = "lstAsientos";
            lstAsientos.Size = new Size(700, 304);
            lstAsientos.TabIndex = 4;
            lstAsientos.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(88, 556);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(169, 37);
            btnConsultar.TabIndex = 5;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(545, 556);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(169, 37);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 642);
            Controls.Add(btnSalir);
            Controls.Add(btnConsultar);
            Controls.Add(lstAsientos);
            Controls.Add(btnRegistrar);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(lblTitulo);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label label1;
        private TextBox txtNombre;
        private Button btnRegistrar;
        private ListBox lstAsientos;
        private Button btnConsultar;
        private Button btnSalir;
    }
}
