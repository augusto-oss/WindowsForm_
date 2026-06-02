namespace WindowsForms_3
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
            textBox1_altura = new TextBox();
            label1_altura = new Label();
            label2 = new Label();
            textBox2_peso = new TextBox();
            label3 = new Label();
            label_peso = new Label();
            label5_situacao = new Label();
            button3 = new Button();
            label1_imc_resultado = new Label();
            label4_resultado_situacao = new Label();
            SuspendLayout();
            // 
            // textBox1_altura
            // 
            textBox1_altura.Location = new Point(359, 203);
            textBox1_altura.Name = "textBox1_altura";
            textBox1_altura.Size = new Size(100, 23);
            textBox1_altura.TabIndex = 0;
            // 
            // label1_altura
            // 
            label1_altura.AutoSize = true;
            label1_altura.Location = new Point(387, 185);
            label1_altura.Name = "label1_altura";
            label1_altura.Size = new Size(39, 15);
            label1_altura.TabIndex = 1;
            label1_altura.Text = "Altura";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(349, 72);
            label2.Name = "label2";
            label2.Size = new Size(130, 23);
            label2.TabIndex = 2;
            label2.Text = "CALCULADORA";
            // 
            // textBox2_peso
            // 
            textBox2_peso.Location = new Point(359, 125);
            textBox2_peso.Name = "textBox2_peso";
            textBox2_peso.Size = new Size(100, 23);
            textBox2_peso.TabIndex = 3;
            textBox2_peso.TextChanged += textBox2_peso_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(393, 107);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 4;
            label3.Text = "Peso";
            label3.Click += label3_Click;
            // 
            // label_peso
            // 
            label_peso.AutoSize = true;
            label_peso.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_peso.Location = new Point(377, 252);
            label_peso.Name = "label_peso";
            label_peso.Size = new Size(49, 26);
            label_peso.TabIndex = 5;
            label_peso.Text = "IMC";
            label_peso.Click += label_peso_Click;
            // 
            // label5_situacao
            // 
            label5_situacao.AutoSize = true;
            label5_situacao.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5_situacao.Location = new Point(368, 314);
            label5_situacao.Name = "label5_situacao";
            label5_situacao.Size = new Size(77, 21);
            label5_situacao.TabIndex = 6;
            label5_situacao.Text = "Situação";
            // 
            // button3
            // 
            button3.Location = new Point(368, 401);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 9;
            button3.Text = "SAIR";
            button3.UseVisualStyleBackColor = true;
            // 
            // label1_imc_resultado
            // 
            label1_imc_resultado.AutoSize = true;
            label1_imc_resultado.BackColor = SystemColors.ControlLight;
            label1_imc_resultado.Font = new Font("Segoe UI Symbol", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1_imc_resultado.Location = new Point(359, 278);
            label1_imc_resultado.Name = "label1_imc_resultado";
            label1_imc_resultado.Size = new Size(87, 17);
            label1_imc_resultado.TabIndex = 10;
            label1_imc_resultado.Text = "Resultado...";
            // 
            // label4_resultado_situacao
            // 
            label4_resultado_situacao.AutoSize = true;
            label4_resultado_situacao.BackColor = SystemColors.ControlLight;
            label4_resultado_situacao.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4_resultado_situacao.Location = new Point(370, 345);
            label4_resultado_situacao.Name = "label4_resultado_situacao";
            label4_resultado_situacao.Size = new Size(75, 17);
            label4_resultado_situacao.TabIndex = 11;
            label4_resultado_situacao.Text = "Resultado";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4_resultado_situacao);
            Controls.Add(label1_imc_resultado);
            Controls.Add(button3);
            Controls.Add(label5_situacao);
            Controls.Add(label_peso);
            Controls.Add(label3);
            Controls.Add(textBox2_peso);
            Controls.Add(label2);
            Controls.Add(label1_altura);
            Controls.Add(textBox1_altura);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1_altura;
        private Label label1_altura;
        private Label label2;
        private TextBox textBox2_peso;
        private Label label3;
        private Label label_peso;
        private Label label5_situacao;
        private Button button3;
        private Label label1_imc_resultado;
        private Label label4_resultado_situacao;
    }
}
