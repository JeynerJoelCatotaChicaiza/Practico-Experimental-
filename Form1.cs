using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AsignacionAsientos_uea
{
    public partial class Form1 : Form
    {
        Queue<string> colaAsientos = new Queue<string>();
        int asiento = 1;

        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre de la persona.");
                txtNombre.Focus();
                return;
            }

            if (asiento > 30)
            {
                MessageBox.Show("Todos los asientos han sido asignados.");
                return;
            }

            string registro = "Asiento " + asiento + " - " + txtNombre.Text.Trim();

            colaAsientos.Enqueue(registro);

            MessageBox.Show("Asiento asignado correctamente.");

            asiento++;

            txtNombre.Clear();
            txtNombre.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            lstAsientos.Items.Clear();

            foreach (string registro in colaAsientos)
            {
                lstAsientos.Items.Add(registro);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            {
                Application.Exit();
            }
        }
    }
}