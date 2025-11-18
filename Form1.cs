namespace HelloWindowsForms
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double peso = double.Parse(txtPeso.Text);
            double altura = double.Parse(txtAltura.Text);
            double imc = peso / (altura * altura);
            lblResultado.Text = $"IMC Calculado: {imc:F2}";

            if (imc < 18.5)
            {
                lblInterpretacao.Text = ("Abaixo do peso");
            }

            else if (imc >= 18.5 && imc <= 24.9)
            {
                lblInterpretacao.Text = ("Peso normal");
            }

            else if (imc >= 25 && imc <= 29.9)
            {
                lblInterpretacao.Text = ("Sobrepeso");
            }

            else if (imc >= 30 && imc <= 34.9)
            {
                lblInterpretacao.Text = ("Obesidade Grau I");
            }

            else if (imc >= 35 && imc <= 39.9)
            {
                lblInterpretacao.Text = ("Obesidade Grau II");
            }

            else
            {
                lblInterpretacao.Text = ("Obesidade Grau III ou mais");
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
