namespace Teste1
{
    partial class VisuVeiculo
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
            button3 = new System.Windows.Forms.Button();
            dataGridView1 = new System.Windows.Forms.DataGridView();
            Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            button4 = new System.Windows.Forms.Button();
            textBox1 = new System.Windows.Forms.TextBox();
            comboBox1 = new System.Windows.Forms.ComboBox();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            button1 = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            comboBox2 = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            comboBox3 = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button3
            // 
            button3.Location = new System.Drawing.Point(12, 12);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(95, 43);
            button3.TabIndex = 10;
            button3.Text = "Voltar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dataGridView1.Location = new System.Drawing.Point(123, 70);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new System.Drawing.Size(543, 150);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Código";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Modelo";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Placa";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Ano";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Marca";
            Column5.Name = "Column5";
            // 
            // button4
            // 
            button4.Location = new System.Drawing.Point(528, 418);
            button4.Name = "button4";
            button4.Size = new System.Drawing.Size(75, 23);
            button4.TabIndex = 19;
            button4.Text = "Confirmar";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(461, 389);
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(205, 23);
            textBox1.TabIndex = 18;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new System.Drawing.Point(572, 360);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new System.Drawing.Size(94, 23);
            comboBox1.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(475, 342);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(191, 15);
            label4.TabIndex = 16;
            label4.Text = "Selecione o código a ser atualizado";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Segoe UI", 20F);
            label3.Location = new System.Drawing.Point(503, 301);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(121, 37);
            label3.TabIndex = 15;
            label3.Text = "Atualizar";
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(107, 389);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(75, 23);
            button1.TabIndex = 23;
            button1.Text = "Confirmar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(58, 342);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(183, 15);
            label1.TabIndex = 22;
            label1.Text = "Selecione o código a ser deletado";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new System.Drawing.Point(47, 360);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new System.Drawing.Size(205, 23);
            comboBox2.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI", 20F);
            label2.Location = new System.Drawing.Point(95, 301);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(103, 37);
            label2.TabIndex = 20;
            label2.Text = "Deletar";
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new System.Drawing.Point(461, 360);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new System.Drawing.Size(93, 23);
            comboBox3.TabIndex = 24;
            // 
            // VisuVeiculo
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(comboBox3);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(comboBox2);
            Controls.Add(label2);
            Controls.Add(button4);
            Controls.Add(textBox1);
            Controls.Add(comboBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dataGridView1);
            Controls.Add(button3);
            Name = "VisuVeiculo";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "VisuVeiculo";
            Load += VisuVeiculo_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.ComboBox comboBox3;
    }
}