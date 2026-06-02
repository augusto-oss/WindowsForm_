namespace WindowsForm_5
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
            valor_label1 = new Label();
            caixinha_textBox1 = new TextBox();
            valor_label2 = new Label();
            caixinha_textBox2 = new TextBox();
            somar_button1 = new Button();
            sub_button2 = new Button();
            div_button3 = new Button();
            multi_button4 = new Button();
            SuspendLayout();
            // 
            // valor_label1
            // 
            valor_label1.AutoSize = true;
            valor_label1.Location = new Point(39, 39);
            valor_label1.Name = "valor_label1";
            valor_label1.Size = new Size(77, 15);
            valor_label1.TabIndex = 0;
            valor_label1.Text = "Digite o Valor";
            // 
            // caixinha_textBox1
            // 
            caixinha_textBox1.Location = new Point(122, 36);
            caixinha_textBox1.Name = "caixinha_textBox1";
            caixinha_textBox1.Size = new Size(78, 23);
            caixinha_textBox1.TabIndex = 1;
            // 
            // valor_label2
            // 
            valor_label2.AutoSize = true;
            valor_label2.Location = new Point(39, 89);
            valor_label2.Name = "valor_label2";
            valor_label2.Size = new Size(99, 15);
            valor_label2.TabIndex = 2;
            valor_label2.Text = "Digite outro valor";
            // 
            // caixinha_textBox2
            // 
            caixinha_textBox2.Location = new Point(144, 86);
            caixinha_textBox2.Name = "caixinha_textBox2";
            caixinha_textBox2.Size = new Size(85, 23);
            caixinha_textBox2.TabIndex = 3;
            // 
            // somar_button1
            // 
            somar_button1.Location = new Point(39, 168);
            somar_button1.Name = "somar_button1";
            somar_button1.Size = new Size(54, 35);
            somar_button1.TabIndex = 4;
            somar_button1.Text = "+";
            somar_button1.UseVisualStyleBackColor = true;
            somar_button1.Click += somar_button1_Click;
            // 
            // sub_button2
            // 
            sub_button2.Location = new Point(125, 168);
            sub_button2.Name = "sub_button2";
            sub_button2.Size = new Size(56, 35);
            sub_button2.TabIndex = 5;
            sub_button2.Text = "-";
            sub_button2.UseVisualStyleBackColor = true;
            sub_button2.Click += sub_button2_Click;
            // 
            // div_button3
            // 
            div_button3.Location = new Point(218, 168);
            div_button3.Name = "div_button3";
            div_button3.Size = new Size(55, 35);
            div_button3.TabIndex = 6;
            div_button3.Text = "/";
            div_button3.UseVisualStyleBackColor = true;
            div_button3.Click += div_button3_Click;
            // 
            // multi_button4
            // 
            multi_button4.Location = new Point(316, 168);
            multi_button4.Name = "multi_button4";
            multi_button4.Size = new Size(54, 35);
            multi_button4.TabIndex = 7;
            multi_button4.Text = "*";
            multi_button4.UseVisualStyleBackColor = true;
            multi_button4.Click += multi_button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(404, 220);
            Controls.Add(multi_button4);
            Controls.Add(div_button3);
            Controls.Add(sub_button2);
            Controls.Add(somar_button1);
            Controls.Add(caixinha_textBox2);
            Controls.Add(valor_label2);
            Controls.Add(caixinha_textBox1);
            Controls.Add(valor_label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label valor_label1;
        private TextBox caixinha_textBox1;
        private Label valor_label2;
        private TextBox caixinha_textBox2;
        private Button somar_button1;
        private Button sub_button2;
        private Button div_button3;
        private Button multi_button4;
    }
}
