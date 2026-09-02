using System;
using System.Windows.Forms;

namespace PARCIAL_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // BOTÓN 1: REGISTRAR CONTRIBUYENTE
        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = textBox1.Text;
            string dui = textBox2.Text;

            if (nombre == "" || dui == "")
            {
                MessageBox.Show(
                    "Complete el nombre y DUI/NIT.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MessageBox.Show(
                "Contribuyente registrado correctamente.\n\n" +
                "Nombre: " + nombre + "\n" +
                "DUI/NIT: " + dui,
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }


        // BOTÓN 2: REGISTRAR ACTIVIDAD ECONÓMICA
        private void button2_Click(object sender, EventArgs e)
        {
            string actividad = textBox3.Text;

            if (actividad == "")
            {
                MessageBox.Show(
                    "Ingrese la actividad económica.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MessageBox.Show(
                "Actividad económica registrada:\n\n" +
                actividad,
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }


        // BOTÓN 3: CALCULAR IMPUESTO
        private void button3_Click(object sender, EventArgs e)
        {
            double ingresos;

            if (!double.TryParse(textBox4.Text, out ingresos))
            {
                MessageBox.Show(
                    "Ingrese un valor numérico válido para los ingresos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            if (ingresos < 0)
            {
                MessageBox.Show(
                    "Los ingresos no pueden ser negativos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            // Tasa utilizada solamente como ejemplo académico
            double tasa = 0.01;

            double impuesto = ingresos * tasa;

            textBox5.Text = impuesto.ToString("C2");

            MessageBox.Show(
                "Cálculo realizado correctamente.\n\n" +
                "Ingresos: $" + ingresos.ToString("N2") + "\n" +
                "Impuesto de ejemplo: $" + impuesto.ToString("N2"),
                "Resultado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }


        // BOTÓN 4: CONSULTAR INFORMACIÓN
        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "IMPUESTO A LAS ACTIVIDADES ECONÓMICAS\n\n" +
                "Su función está relacionada con la recaudación " +
                "de recursos y el control de las actividades " +
                "económicas, de acuerdo con la normativa aplicable.\n\n" +
                "Los recursos tributarios pueden contribuir al " +
                "financiamiento de servicios y desarrollo local.",
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }


        // BOTÓN 5: LIMPIAR
        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();

            MessageBox.Show(
                "Campos limpiados correctamente.",
                "Limpiar",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }


        // BOTÓN 6: SALIR
        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que desea salir?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }


        // EVENTOS QUE YA TENÍAS
        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
