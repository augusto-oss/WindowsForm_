namespace WindowsForm_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void somar_button1_Click(object sender, EventArgs e)
        {
            double valor1, valor2, resultado;

            valor1 = double.Parse(caixinha_textBox1.Text);
            valor2 = double.Parse(caixinha_textBox2.Text);

            resultado = valor1 + valor2;

            MessageBox.Show($"O resultado é {resultado}");
        }

        private void sub_button2_Click(object sender, EventArgs e)
        {
            double valor1, valor2, resultado;

            valor1 = double.Parse(caixinha_textBox1.Text);
            valor2 = double.Parse(caixinha_textBox2.Text);

            resultado = valor1 - valor2;

            MessageBox.Show($"O resultado é {resultado}");
        }

        private void div_button3_Click(object sender, EventArgs e)
        {
            double valor1, valor2, resultado;

            valor1 = double.Parse(caixinha_textBox1.Text);
            valor2 = double.Parse(caixinha_textBox2.Text);

            resultado = valor1 / valor2;

            MessageBox.Show($"O resultado é {resultado}");
        }

        private void multi_button4_Click(object sender, EventArgs e)
        {
            double valor1, valor2, resultado;

            valor1 = double.Parse(caixinha_textBox1.Text);
            valor2 = double.Parse(caixinha_textBox2.Text);

            resultado = valor1 * valor2;

            MessageBox.Show($"O resultado é {resultado}");
        }
    }
}
