namespace prova_eletiva
{
    public partial class Form1 : Form
    {
        float valueSaldo = 0.00f;
        List<float> totalCredito = new List<float>();
        List<float> totalDebito = new List<float>();
        StreamWriter streamWriter = null;
        DateTime dataAtual = DateTime.Now;
        //Guarda as informações, como saldo, data e etc
        public Form1()
        {
            InitializeComponent();
            saldo.Text = valueSaldo.ToString();
            //Começa o forms e apresenta o saldo inicial
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbxOperacao.Text) || string.IsNullOrEmpty(txbValorOp.Text))
            {
                MessageBox.Show("Erro: Operação inválida");
                return;
            }
            //Se a operação ou valor estiver errado, mostra erro
            float valorOp = float.Parse(txbValorOp.Text);

            if (cbxOperacao.Text == "Credito")
            {
                valueSaldo = valueSaldo + valorOp;
                totalCredito.Add(valorOp);
            }
            else if (cbxOperacao.Text == "Debito")
            {
                valueSaldo = valueSaldo - valorOp;
                totalDebito.Add(valorOp);
            }
          
            saldo.Text = valueSaldo.ToString();
       
            txbValorOp.Text = "";
            
            MessageBox.Show("Registrado com sucesso!");
    
        }


        private void btnExtrato_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txbNome.Text))
                {
                    MessageBox.Show("Erro: Nome precisa ser preenchido");
                    return;
                }
                //Confirmação de nome

                streamWriter = new StreamWriter("C:\\Users\\Aluno\\Downloads\\Extrato.txt");
                //serve para escrever textos 
                streamWriter.WriteLine("------ Extrato ------");
                streamWriter.WriteLine("Nome: " + txbNome.Text);
                // nome da pessoa
                streamWriter.WriteLine("Data: " + dataAtual.ToString());
                //data
                streamWriter.WriteLine("---------------------");
                streamWriter.WriteLine("Total em Crédito: " + totalCredito.Sum().ToString());
                //total de créditos
                streamWriter.WriteLine("Total em Débito: " + totalDebito.Sum().ToString());
                streamWriter.WriteLine("---------------------");
                //total em débito
                streamWriter.WriteLine("Saldo: " + valueSaldo.ToString());
                //se a pasta não existir, cabeçalho, soma de todos os créditos
                streamWriter.Close();
                //fecha
                MessageBox.Show("Extrato gerado com sucesso!");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void gbBoxSaldo_Enter(object sender, EventArgs e)
        {

        }

        private void cbxOperacao_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}