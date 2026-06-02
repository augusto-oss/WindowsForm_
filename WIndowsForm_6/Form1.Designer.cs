namespace WIndowsForm_6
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
            nome_label1 = new Label();
            dat_nasc_label2 = new Label();
            estad_civil_label3 = new Label();
            telefone_label4 = new Label();
            nome_textBox1 = new TextBox();
            data_picker1 = new DateTimePicker();
            estado_civil_comboBox1 = new ComboBox();
            groupBox1 = new GroupBox();
            casap_checkBox1 = new CheckBox();
            veip_checkBox2 = new CheckBox();
            this.cadalt_button1 = new Button();
            this.exc_button2 = new Button();
            this.limpar_button3 = new Button();
            lista_listBox1 = new ListBox();
            telefone_TextBox1 = new MaskedTextBox();
            dataGridView1 = new DataGridView();
            outros_radioButton1 = new RadioButton();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // nome_label1
            // 
            nome_label1.AutoSize = true;
            nome_label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nome_label1.Location = new Point(58, 41);
            nome_label1.Name = "nome_label1";
            nome_label1.Size = new Size(49, 17);
            nome_label1.TabIndex = 0;
            nome_label1.Text = "Nome:";
            // 
            // dat_nasc_label2
            // 
            dat_nasc_label2.AutoSize = true;
            dat_nasc_label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dat_nasc_label2.Location = new Point(58, 66);
            dat_nasc_label2.Name = "dat_nasc_label2";
            dat_nasc_label2.Size = new Size(137, 17);
            dat_nasc_label2.TabIndex = 1;
            dat_nasc_label2.Text = "Data de Nascimento:";
            // 
            // estad_civil_label3
            // 
            estad_civil_label3.AutoSize = true;
            estad_civil_label3.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            estad_civil_label3.Location = new Point(58, 97);
            estad_civil_label3.Name = "estad_civil_label3";
            estad_civil_label3.Size = new Size(82, 15);
            estad_civil_label3.TabIndex = 2;
            estad_civil_label3.Text = "Estado Civil:";
            // 
            // telefone_label4
            // 
            telefone_label4.AutoSize = true;
            telefone_label4.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            telefone_label4.Location = new Point(58, 126);
            telefone_label4.Name = "telefone_label4";
            telefone_label4.Size = new Size(65, 15);
            telefone_label4.TabIndex = 3;
            telefone_label4.Text = "Telefone:";
            // 
            // nome_textBox1
            // 
            nome_textBox1.Location = new Point(107, 40);
            nome_textBox1.Name = "nome_textBox1";
            nome_textBox1.Size = new Size(277, 23);
            nome_textBox1.TabIndex = 4;
            // 
            // data_picker1
            // 
            data_picker1.Format = DateTimePickerFormat.Short;
            data_picker1.Location = new Point(201, 66);
            data_picker1.Name = "data_picker1";
            data_picker1.Size = new Size(183, 23);
            data_picker1.TabIndex = 5;
            data_picker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // estado_civil_comboBox1
            // 
            estado_civil_comboBox1.FormattingEnabled = true;
            estado_civil_comboBox1.Location = new Point(135, 94);
            estado_civil_comboBox1.Name = "estado_civil_comboBox1";
            estado_civil_comboBox1.Size = new Size(249, 23);
            estado_civil_comboBox1.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Controls.Add(outros_radioButton1);
            groupBox1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(48, 179);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(336, 101);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sexo";
            groupBox1.UseWaitCursor = true;
            // 
            // casap_checkBox1
            // 
            casap_checkBox1.AutoSize = true;
            casap_checkBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            casap_checkBox1.Location = new Point(58, 152);
            casap_checkBox1.Name = "casap_checkBox1";
            casap_checkBox1.Size = new Size(148, 21);
            casap_checkBox1.TabIndex = 0;
            casap_checkBox1.Text = "Possui Casa Própria";
            casap_checkBox1.UseVisualStyleBackColor = true;
            // 
            // veip_checkBox2
            // 
            veip_checkBox2.AutoSize = true;
            veip_checkBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            veip_checkBox2.Location = new Point(212, 152);
            veip_checkBox2.Name = "veip_checkBox2";
            veip_checkBox2.Size = new Size(116, 21);
            veip_checkBox2.TabIndex = 13;
            veip_checkBox2.Text = "Possui Veículo";
            veip_checkBox2.UseVisualStyleBackColor = true;
            // 
            // cadalt_button1
            // 
            this.cadalt_button1.BackColor = SystemColors.ControlLightLight;
            this.cadalt_button1.BackgroundImageLayout = ImageLayout.Center;
            this.cadalt_button1.FlatAppearance.BorderColor = Color.Black;
            this.cadalt_button1.FlatStyle = FlatStyle.Flat;
            this.cadalt_button1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.cadalt_button1.Location = new Point(48, 287);
            this.cadalt_button1.Name = "cadalt_button1";
            this.cadalt_button1.Size = new Size(158, 30);
            this.cadalt_button1.TabIndex = 14;
            this.cadalt_button1.Text = "Cadastrar | Alterar";
            this.cadalt_button1.UseVisualStyleBackColor = false;
            // 
            // exc_button2
            // 
            this.exc_button2.FlatStyle = FlatStyle.Popup;
            this.exc_button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.exc_button2.Location = new Point(212, 286);
            this.exc_button2.Name = "exc_button2";
            this.exc_button2.Size = new Size(88, 30);
            this.exc_button2.TabIndex = 15;
            this.exc_button2.Text = "Excluir";
            this.exc_button2.UseVisualStyleBackColor = true;
            // 
            // limpar_button3
            // 
            this.limpar_button3.FlatStyle = FlatStyle.Flat;
            this.limpar_button3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.limpar_button3.Location = new Point(306, 286);
            this.limpar_button3.Name = "limpar_button3";
            this.limpar_button3.Size = new Size(78, 30);
            this.limpar_button3.TabIndex = 16;
            this.limpar_button3.Text = "Limpar";
            this.limpar_button3.UseVisualStyleBackColor = true;
            // 
            // lista_listBox1
            // 
            lista_listBox1.FormattingEnabled = true;
            lista_listBox1.ItemHeight = 15;
            lista_listBox1.Location = new Point(48, 323);
            lista_listBox1.Name = "lista_listBox1";
            lista_listBox1.Size = new Size(336, 64);
            lista_listBox1.TabIndex = 19;
            // 
            // telefone_TextBox1
            // 
            telefone_TextBox1.Location = new Point(135, 118);
            telefone_TextBox1.Mask = "(99) 0 0000-0000";
            telefone_TextBox1.Name = "telefone_TextBox1";
            telefone_TextBox1.Size = new Size(249, 23);
            telefone_TextBox1.TabIndex = 20;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(48, 403);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(336, 80);
            dataGridView1.TabIndex = 21;
            // 
            // outros_radioButton1
            // 
            outros_radioButton1.AutoSize = true;
            outros_radioButton1.Location = new Point(229, 42);
            outros_radioButton1.Name = "outros_radioButton1";
            outros_radioButton1.Size = new Size(75, 24);
            outros_radioButton1.TabIndex = 3;
            outros_radioButton1.TabStop = true;
            outros_radioButton1.Text = "Outros";
            outros_radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(131, 42);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(92, 24);
            radioButton1.TabIndex = 4;
            radioButton1.TabStop = true;
            radioButton1.Text = "Feminino";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(22, 42);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(98, 24);
            radioButton2.TabIndex = 5;
            radioButton2.TabStop = true;
            radioButton2.Text = "Masculino";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(443, 495);
            Controls.Add(dataGridView1);
            Controls.Add(telefone_TextBox1);
            Controls.Add(lista_listBox1);
            Controls.Add(this.limpar_button3);
            Controls.Add(this.exc_button2);
            Controls.Add(this.cadalt_button1);
            Controls.Add(veip_checkBox2);
            Controls.Add(casap_checkBox1);
            Controls.Add(groupBox1);
            Controls.Add(estado_civil_comboBox1);
            Controls.Add(data_picker1);
            Controls.Add(nome_textBox1);
            Controls.Add(telefone_label4);
            Controls.Add(estad_civil_label3);
            Controls.Add(dat_nasc_label2);
            Controls.Add(nome_label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nome_label1;
        private Label dat_nasc_label2;
        private Label estad_civil_label3;
        private Label telefone_label4;
        private TextBox nome_textBox1;
        private DateTimePicker data_picker1;
        private ComboBox estado_civil_comboBox1;
        private GroupBox groupBox1;
        private CheckBox masc_checkBox3;
        private CheckBox casap_checkBox1;
        private CheckBox veip_checkBox2;
        private Button button1;
        private Button button2;
        private Button button3;
        private ListBox lista_listBox1;
        private MaskedTextBox telefone_TextBox1;
        private DataGridView dataGridView1;
        private RadioButton radioButton1;
        private RadioButton outros_radioButton1;
        private RadioButton radioButton2;
    }
}
