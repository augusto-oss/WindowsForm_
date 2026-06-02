namespace WindowsForms_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label_peso_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_peso_TextChanged(object sender, EventArgs e)
        { }
            private void textBox2_peso_Click(object sender, EventArgs e)
            {
            double altura, peso, imc;

            peso = Convert.ToDouble(textBox2_peso.Text);
            altura = Convert.ToDouble(textBox1_altura.Text);

            imc = peso / (altura * altura);

            label1_imc_resultado.Text = imc.ToString("F2");

            if (imc < 18)
            {
                label4_resultado_situacao.Text = "Abaixo do peso";
            }
            else if (imc >= 18 && imc < 25)
            {
                label4_resultado_situacao.Text = "Peso normal";
            }
            else if (imc >= 25 && imc < 30)
            {
                label4_resultado_situacao.Text = "Sobrepeso";
            }
            else if (imc >= 30 && imc < 35)
            {
                label4_resultado_situacao.Text = "Obesidade grau I";
            }
            else if (imc >= 35 && imc < 40)
            {
                label4_resultado_situacao.Text = "Obesidade grau II";
            }
            else
            {
                label4_resultado_situacao.Text = "Obesidade grau III";
            }
            }
        }
    }

