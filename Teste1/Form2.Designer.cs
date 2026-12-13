namespace Teste1
{
    partial class TelaCarros
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label3 = new System.Windows.Forms.Label();
            Txt_modeloCarro = new System.Windows.Forms.Label();
            Txt_marcaCarro = new System.Windows.Forms.Label();
            Txt_anoCarro = new System.Windows.Forms.Label();
            Txt_placaCarro = new System.Windows.Forms.Label();
            comboBox1 = new System.Windows.Forms.ComboBox();
            textBox1 = new System.Windows.Forms.TextBox();
            textBox2 = new System.Windows.Forms.TextBox();
            button1 = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            BtnAdicionar_Carro = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 50F);
            label3.Location = new System.Drawing.Point(206, 9);
            label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(284, 76);
            label3.TabIndex = 8;
            label3.Text = "Veículos";
            // 
            // Txt_modeloCarro
            // 
            Txt_modeloCarro.AutoSize = true;
            Txt_modeloCarro.Font = new System.Drawing.Font("Segoe UI", 20F);
            Txt_modeloCarro.Location = new System.Drawing.Point(142, 158);
            Txt_modeloCarro.Name = "Txt_modeloCarro";
            Txt_modeloCarro.Size = new System.Drawing.Size(110, 37);
            Txt_modeloCarro.TabIndex = 9;
            Txt_modeloCarro.Text = "Modelo";
            // 
            // Txt_marcaCarro
            // 
            Txt_marcaCarro.AutoSize = true;
            Txt_marcaCarro.Font = new System.Drawing.Font("Segoe UI", 20F);
            Txt_marcaCarro.Location = new System.Drawing.Point(142, 338);
            Txt_marcaCarro.Name = "Txt_marcaCarro";
            Txt_marcaCarro.Size = new System.Drawing.Size(90, 37);
            Txt_marcaCarro.TabIndex = 10;
            Txt_marcaCarro.Text = "Marca";
            // 
            // Txt_anoCarro
            // 
            Txt_anoCarro.AutoSize = true;
            Txt_anoCarro.Font = new System.Drawing.Font("Segoe UI", 20F);
            Txt_anoCarro.Location = new System.Drawing.Point(142, 280);
            Txt_anoCarro.Name = "Txt_anoCarro";
            Txt_anoCarro.Size = new System.Drawing.Size(65, 37);
            Txt_anoCarro.TabIndex = 11;
            Txt_anoCarro.Text = "Ano";
            // 
            // Txt_placaCarro
            // 
            Txt_placaCarro.AutoSize = true;
            Txt_placaCarro.Font = new System.Drawing.Font("Segoe UI", 20F);
            Txt_placaCarro.Location = new System.Drawing.Point(142, 225);
            Txt_placaCarro.Name = "Txt_placaCarro";
            Txt_placaCarro.Size = new System.Drawing.Size(79, 37);
            Txt_placaCarro.TabIndex = 12;
            Txt_placaCarro.Text = "Placa";
            // 
            // comboBox1
            // 
            comboBox1.Font = new System.Drawing.Font("Segoe UI", 15F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new System.Drawing.Point(282, 339);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new System.Drawing.Size(208, 36);
            comboBox1.TabIndex = 13;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // textBox1
            // 
            textBox1.Font = new System.Drawing.Font("Segoe UI", 15F);
            textBox1.Location = new System.Drawing.Point(282, 162);
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(208, 34);
            textBox1.TabIndex = 14;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Font = new System.Drawing.Font("Segoe UI", 15F);
            textBox2.Location = new System.Drawing.Point(282, 225);
            textBox2.Name = "textBox2";
            textBox2.Size = new System.Drawing.Size(208, 34);
            textBox2.TabIndex = 15;
            // 
            // button1
            // 
            button1.Font = new System.Drawing.Font("Segoe UI", 30F);
            button1.Location = new System.Drawing.Point(556, 502);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(168, 74);
            button1.TabIndex = 16;
            button1.Text = "Marca";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(12, 525);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(130, 51);
            button2.TabIndex = 18;
            button2.Text = "Administrar veículos";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Font = new System.Drawing.Font("Segoe UI", 15F);
            numericUpDown1.Location = new System.Drawing.Point(282, 283);
            numericUpDown1.Maximum = new decimal(new int[] { 2026, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new System.Drawing.Size(208, 34);
            numericUpDown1.TabIndex = 20;
            numericUpDown1.Value = new decimal(new int[] { 1950, 0, 0, 0 });
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // BtnAdicionar_Carro
            // 
            BtnAdicionar_Carro.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            BtnAdicionar_Carro.Location = new System.Drawing.Point(158, 410);
            BtnAdicionar_Carro.Name = "BtnAdicionar_Carro";
            BtnAdicionar_Carro.Size = new System.Drawing.Size(94, 31);
            BtnAdicionar_Carro.TabIndex = 21;
            BtnAdicionar_Carro.Text = "Adicionar";
            BtnAdicionar_Carro.UseVisualStyleBackColor = true;
            BtnAdicionar_Carro.Click += BtnAdicionar_Carro_Click;
            // 
            // TelaCarros
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(736, 588);
            Controls.Add(BtnAdicionar_Carro);
            Controls.Add(numericUpDown1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(comboBox1);
            Controls.Add(Txt_placaCarro);
            Controls.Add(Txt_anoCarro);
            Controls.Add(Txt_marcaCarro);
            Controls.Add(Txt_modeloCarro);
            Controls.Add(label3);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "TelaCarros";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "TelaCarros";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label Txt_modeloCarro;
        private System.Windows.Forms.Label Txt_marcaCarro;
        private System.Windows.Forms.Label Txt_anoCarro;
        private System.Windows.Forms.Label Txt_placaCarro;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button BtnAdicionar_Carro;
    }
}