namespace WForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_limpar_Click(object sender, EventArgs e)
        {
            textBox_nome.Text = "";
            radiobutton_aviao.Checked = false;
            radiobutton_onibus.Checked = false;
            comboBox_destino.Text = "";
            dateTime.Value = DateTime.Now;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.ClientSize = new System.Drawing.Size(837, 416);
            groupBox2.Visible = false;
        }

        private void button3_calcular_Click(object sender, EventArgs e)
        {
            double_gastoDestino, gastoTransporte, gastoTotal;
            switch (comboBox_destino.SelectedIndex) {
                case "SP":
                    gastoDestino = 1000;
                    break;
                case "RJ":
                    gastoDestino = 1500;
                    break;
                case "SC":
                    gastoDestino = 2000;
                    break;
                case "MG":
                    gastoDestino = 2500;
                    break;
                    default:
                    gastoDestino = 0;
                    break;
            }
            //Meio de Transpporte
            if (radiobutton_aviao.Checked)
            {
                gastoTransporte = 500;
            }
            else if (radiobutton_onibus.Checked)
            {
                gastoTransporte = 200;
            }
            else
            {
                gastoTransporte = 0;
            }
        }
    }
}
