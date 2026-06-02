namespace WForm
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
            label_pass_1 = new Label();
            label1 = new Label();
            textBox_nome = new TextBox();
            comboBox_destino = new ComboBox();
            label4 = new Label();
            label2 = new Label();
            dateTime = new DateTimePicker();
            groupBox1 = new GroupBox();
            radiobutton_onibus = new CheckBox();
            radiobutton_aviao = new CheckBox();
            groupBox2 = new GroupBox();
            label11_gastoTotal = new Label();
            label12 = new Label();
            gastoDestino = new Label();
            label10 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label_gastoTransporte = new Label();
            label3 = new Label();
            button1_confirmar = new Button();
            button2_limpar = new Button();
            button3_calcular = new Button();
            button4_sair = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label_pass_1
            // 
            label_pass_1.AutoSize = true;
            label_pass_1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_pass_1.ForeColor = SystemColors.ControlText;
            label_pass_1.Location = new Point(-6, -1);
            label_pass_1.Name = "label_pass_1";
            label_pass_1.Padding = new Padding(250, 0, 250, 0);
            label_pass_1.Size = new Size(822, 37);
            label_pass_1.TabIndex = 0;
            label_pass_1.Text = "RESERVA DE PASSAGEM";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 117);
            label1.Name = "label1";
            label1.Size = new Size(61, 21);
            label1.TabIndex = 1;
            label1.Text = "Nome:";
            // 
            // textBox_nome
            // 
            textBox_nome.Location = new Point(98, 115);
            textBox_nome.Name = "textBox_nome";
            textBox_nome.Size = new Size(273, 23);
            textBox_nome.TabIndex = 2;
            // 
            // comboBox_destino
            // 
            comboBox_destino.FormattingEnabled = true;
            comboBox_destino.Location = new Point(98, 151);
            comboBox_destino.Name = "comboBox_destino";
            comboBox_destino.Size = new Size(121, 23);
            comboBox_destino.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(19, 149);
            label4.Name = "label4";
            label4.Size = new Size(73, 21);
            label4.TabIndex = 7;
            label4.Text = "Destino:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(31, 187);
            label2.Name = "label2";
            label2.Size = new Size(50, 21);
            label2.TabIndex = 8;
            label2.Text = "Data:";
            // 
            // dateTime
            // 
            dateTime.Location = new Point(98, 187);
            dateTime.Name = "dateTime";
            dateTime.Size = new Size(200, 23);
            dateTime.TabIndex = 9;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radiobutton_onibus);
            groupBox1.Controls.Add(radiobutton_aviao);
            groupBox1.Location = new Point(387, 151);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(199, 57);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Meios De Transporte";
            // 
            // radiobutton_onibus
            // 
            radiobutton_onibus.AutoSize = true;
            radiobutton_onibus.Location = new Point(94, 22);
            radiobutton_onibus.Name = "radiobutton_onibus";
            radiobutton_onibus.Size = new Size(64, 19);
            radiobutton_onibus.TabIndex = 1;
            radiobutton_onibus.Text = "Ônibus";
            radiobutton_onibus.UseVisualStyleBackColor = true;
            // 
            // radiobutton_aviao
            // 
            radiobutton_aviao.AutoSize = true;
            radiobutton_aviao.Location = new Point(6, 22);
            radiobutton_aviao.Name = "radiobutton_aviao";
            radiobutton_aviao.Size = new Size(56, 19);
            radiobutton_aviao.TabIndex = 0;
            radiobutton_aviao.Text = "Avião";
            radiobutton_aviao.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label11_gastoTotal);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(gastoDestino);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label_gastoTransporte);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(31, 248);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(555, 74);
            groupBox2.TabIndex = 12;
            groupBox2.TabStop = false;
            groupBox2.Text = "Valores do Pacote";
            // 
            // label11_gastoTotal
            // 
            label11_gastoTotal.AutoSize = true;
            label11_gastoTotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11_gastoTotal.Location = new Point(432, 36);
            label11_gastoTotal.Name = "label11_gastoTotal";
            label11_gastoTotal.Size = new Size(40, 17);
            label11_gastoTotal.TabIndex = 8;
            label11_gastoTotal.Text = "00,00";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(407, 36);
            label12.Name = "label12";
            label12.Size = new Size(23, 17);
            label12.TabIndex = 7;
            label12.Text = "R$";
            // 
            // gastoDestino
            // 
            gastoDestino.AutoSize = true;
            gastoDestino.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gastoDestino.Location = new Point(245, 36);
            gastoDestino.Name = "gastoDestino";
            gastoDestino.Size = new Size(40, 17);
            gastoDestino.TabIndex = 6;
            gastoDestino.Text = "00,00";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(220, 36);
            label10.Name = "label10";
            label10.Size = new Size(23, 17);
            label10.TabIndex = 5;
            label10.Text = "R$";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(407, 19);
            label8.Name = "label8";
            label8.Size = new Size(73, 17);
            label8.TabIndex = 4;
            label8.Text = "Valor total";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(201, 19);
            label7.Name = "label7";
            label7.Size = new Size(118, 17);
            label7.TabIndex = 3;
            label7.Text = "Gasto em Destino";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(6, 16);
            label6.Name = "label6";
            label6.Size = new Size(113, 17);
            label6.TabIndex = 2;
            label6.Text = "Gasto Transporte";
            label6.Click += label6_Click;
            // 
            // label_gastoTransporte
            // 
            label_gastoTransporte.AutoSize = true;
            label_gastoTransporte.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_gastoTransporte.Location = new Point(52, 33);
            label_gastoTransporte.Name = "label_gastoTransporte";
            label_gastoTransporte.Size = new Size(40, 17);
            label_gastoTransporte.TabIndex = 1;
            label_gastoTransporte.Text = "00,00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(27, 33);
            label3.Name = "label3";
            label3.Size = new Size(23, 17);
            label3.TabIndex = 0;
            label3.Text = "R$";
            // 
            // button1_confirmar
            // 
            button1_confirmar.BackColor = Color.CornflowerBlue;
            button1_confirmar.FlatAppearance.BorderColor = Color.FromArgb(255, 255, 192);
            button1_confirmar.ForeColor = SystemColors.ButtonHighlight;
            button1_confirmar.Location = new Point(629, 39);
            button1_confirmar.Name = "button1_confirmar";
            button1_confirmar.Size = new Size(177, 63);
            button1_confirmar.TabIndex = 13;
            button1_confirmar.Text = "Confirmar";
            button1_confirmar.UseVisualStyleBackColor = false;
            // 
            // button2_limpar
            // 
            button2_limpar.BackColor = Color.CornflowerBlue;
            button2_limpar.FlatAppearance.BorderColor = Color.FromArgb(255, 255, 192);
            button2_limpar.ForeColor = SystemColors.ButtonHighlight;
            button2_limpar.Location = new Point(629, 117);
            button2_limpar.Name = "button2_limpar";
            button2_limpar.Size = new Size(177, 63);
            button2_limpar.TabIndex = 15;
            button2_limpar.Text = "Limpar";
            button2_limpar.UseVisualStyleBackColor = false;
            button2_limpar.Click += button2_limpar_Click;
            // 
            // button3_calcular
            // 
            button3_calcular.BackColor = Color.CornflowerBlue;
            button3_calcular.FlatAppearance.BorderColor = Color.FromArgb(255, 255, 192);
            button3_calcular.ForeColor = SystemColors.ButtonHighlight;
            button3_calcular.Location = new Point(629, 205);
            button3_calcular.Name = "button3_calcular";
            button3_calcular.Size = new Size(177, 63);
            button3_calcular.TabIndex = 16;
            button3_calcular.Text = "Calcular";
            button3_calcular.UseVisualStyleBackColor = false;
            button3_calcular.Click += button3_calcular_Click;
            // 
            // button4_sair
            // 
            button4_sair.BackColor = Color.CornflowerBlue;
            button4_sair.FlatAppearance.BorderColor = Color.FromArgb(255, 255, 192);
            button4_sair.ForeColor = SystemColors.ButtonHighlight;
            button4_sair.Location = new Point(629, 284);
            button4_sair.Name = "button4_sair";
            button4_sair.Size = new Size(177, 63);
            button4_sair.TabIndex = 17;
            button4_sair.Text = "Sair";
            button4_sair.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(821, 377);
            Controls.Add(button4_sair);
            Controls.Add(button3_calcular);
            Controls.Add(button2_limpar);
            Controls.Add(button1_confirmar);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dateTime);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(comboBox_destino);
            Controls.Add(textBox_nome);
            Controls.Add(label1);
            Controls.Add(label_pass_1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_pass_1;
        private Label label1;
        private TextBox textBox_nome;
        private ComboBox comboBox_destino;
        private Label label4;
        private Label label2;
        private DateTimePicker dateTime;
        private GroupBox groupBox1;
        private CheckBox radiobutton_onibus;
        private CheckBox radiobutton_aviao;
        private GroupBox groupBox2;
        private Label label6;
        private Label label_gastoTransporte;
        private Label label3;
        private Label label11_gastoTotal;
        private Label label12;
        private Label gastoDestino;
        private Label label10;
        private Label label8;
        private Label label7;
        private Button button1_confirmar;
        private Button button2_limpar;
        private Button button3_calcular;
        private Button button4_sair;
    }
}
