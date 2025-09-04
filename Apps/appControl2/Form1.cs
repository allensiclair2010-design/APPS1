using System;
using System.Windows.Forms;

namespace apps
{
    public partial class Form1 : Form
    {
        private int clickCount = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // LOGIN
        private void btLogin_Click(object sender, EventArgs e)
        {
            if (ctUsuario.Text == "admin" && ctPass.Text == "1234")
                MessageBox.Show("Login correcto!");
            else
                MessageBox.Show("Usuario o contraseña incorrectos");
        }

        // TEMPERATURA
        private void btFaC_Click(object sender, EventArgs e)
        {
            if (double.TryParse(ctFahrenheit1.Text, out double f))
            {
                double c = (f - 32) * 5 / 9;
                ctCelsius2.Text = c.ToString("0.00");
            }
            else
            {
                MessageBox.Show("Ingrese un valor numérico válido en Fahrenheit.");
            }
        }

        private void btCaF_Click(object sender, EventArgs e)
        {
            if (double.TryParse(ctCelsius1.Text, out double c))
            {
                double f = (c * 9 / 5) + 32;
                ctFahrenheit2.Text = f.ToString("0.00");
            }
            else
            {
                MessageBox.Show("Ingrese un valor numérico válido en Celsius.");
            }
        }

        // CLICK PANEL
        private void click_panel_MouseClick(object sender, MouseEventArgs e)
        {
            clickCount++;
            lClicks.Text = clickCount.ToString();
        }

        // IMC
        private void BtCalcular_Click(object sender, EventArgs e)
        {
            if (double.TryParse(ctPeso.Text, out double peso) && double.TryParse(ctAltura.Text, out double alturaCm))
            {
                double alturaM = alturaCm / 100;
                double imc = peso / (alturaM * alturaM);
                IMC.Text = imc.ToString("0.00");

                if (imc < 18.5)
                    lClasificacion.Text = "Bajo peso";
                else if (imc < 25)
                    lClasificacion.Text = "Normal";
                else if (imc < 30)
                    lClasificacion.Text = "Sobrepeso";
                else
                    lClasificacion.Text = "Obesidad";
            }
            else
            {
                MessageBox.Show("Ingrese valores numéricos válidos para peso y altura.");
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
