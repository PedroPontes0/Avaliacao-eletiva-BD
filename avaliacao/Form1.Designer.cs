namespace prova_eletiva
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
            gbBoxSaldo = new GroupBox();
            btnExtrato = new Button();
            saldo = new Label();
            label1 = new Label();
            cbxOperacao = new ComboBox();
            btnRegistrar = new Button();
            label2 = new Label();
            txbValorOp = new TextBox();
            label3 = new Label();
            txbNome = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            gbBoxSaldo.SuspendLayout();
            SuspendLayout();
            // 
            // gbBoxSaldo
            // 
            gbBoxSaldo.Controls.Add(btnExtrato);
            gbBoxSaldo.Controls.Add(saldo);
            gbBoxSaldo.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbBoxSaldo.Location = new Point(240, 172);
            gbBoxSaldo.Name = "gbBoxSaldo";
            gbBoxSaldo.Size = new Size(240, 48);
            gbBoxSaldo.TabIndex = 0;
            gbBoxSaldo.TabStop = false;
            gbBoxSaldo.Text = "Saldo";
            // 
            // btnExtrato
            // 
            btnExtrato.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExtrato.Location = new Point(159, 17);
            btnExtrato.Name = "btnExtrato";
            btnExtrato.Size = new Size(75, 23);
            btnExtrato.TabIndex = 1;
            btnExtrato.Text = "Extrato";
            btnExtrato.UseVisualStyleBackColor = true;
            btnExtrato.Click += btnExtrato_Click;
            // 
            // saldo
            // 
            saldo.AutoSize = true;
            saldo.Font = new Font("Segoe UI", 12F);
            saldo.Location = new Point(6, 19);
            saldo.Name = "saldo";
            saldo.Size = new Size(59, 21);
            saldo.TabIndex = 0;
            saldo.Text = "0,00R$";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(18, 133);
            label1.Name = "label1";
            label1.Size = new Size(168, 21);
            label1.TabIndex = 1;
            label1.Text = "Método de pagamento";
            label1.Click += label1_Click_1;
            // 
            // cbxOperacao
            // 
            cbxOperacao.FormattingEnabled = true;
            cbxOperacao.Items.AddRange(new object[] { "Debito", "Credito" });
            cbxOperacao.Location = new Point(18, 157);
            cbxOperacao.Name = "cbxOperacao";
            cbxOperacao.Size = new Size(116, 23);
            cbxOperacao.TabIndex = 2;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(343, 378);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(148, 60);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(18, 199);
            label2.Name = "label2";
            label2.Size = new Size(46, 21);
            label2.TabIndex = 5;
            label2.Text = "Valor";
            label2.Click += label2_Click_1;
            // 
            // txbValorOp
            // 
            txbValorOp.Location = new Point(18, 228);
            txbValorOp.Name = "txbValorOp";
            txbValorOp.Size = new Size(116, 23);
            txbValorOp.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 21);
            label3.Name = "label3";
            label3.Size = new Size(45, 17);
            label3.TabIndex = 7;
            label3.Text = "Nome";
            // 
            // txbNome
            // 
            txbNome.Location = new Point(12, 50);
            txbNome.Name = "txbNome";
            txbNome.Size = new Size(194, 23);
            txbNome.TabIndex = 8;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Location = new Point(197, 0);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(304, 29);
            dateTimePicker1.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(503, 450);
            Controls.Add(dateTimePicker1);
            Controls.Add(txbNome);
            Controls.Add(label3);
            Controls.Add(txbValorOp);
            Controls.Add(label2);
            Controls.Add(btnRegistrar);
            Controls.Add(cbxOperacao);
            Controls.Add(label1);
            Controls.Add(gbBoxSaldo);
            Name = "Form1";
            Text = "Form1";
            gbBoxSaldo.ResumeLayout(false);
            gbBoxSaldo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbBoxSaldo;
        private Label saldo;
        private Label label1;
        private ComboBox cbxOperacao;
        private Button btnRegistrar;
        private Label label2;
        private TextBox txbValorOp;
        private Label label3;
        private TextBox txbNome;
        private Button btnExtrato;
        private DateTimePicker dateTimePicker1;
    }
}
