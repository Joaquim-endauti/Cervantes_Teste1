namespace Teste1
{
    partial class TelaMarcas
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            textBox2 = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            BtnCancelar = new System.Windows.Forms.Button();
            BtnAdicionar = new System.Windows.Forms.Button();
            label3 = new System.Windows.Forms.Label();
            button1 = new System.Windows.Forms.Button();
            MostrarMarca = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Cursor = System.Windows.Forms.Cursors.IBeam;
            textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            textBox2.Location = new System.Drawing.Point(263, 219);
            textBox2.Name = "textBox2";
            textBox2.Size = new System.Drawing.Size(191, 38);
            textBox2.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            label2.Location = new System.Drawing.Point(163, 222);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(86, 31);
            label2.TabIndex = 2;
            label2.Text = "Nome";
            // 
            // BtnCancelar
            // 
            BtnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            BtnCancelar.Location = new System.Drawing.Point(374, 303);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new System.Drawing.Size(91, 31);
            BtnCancelar.TabIndex = 5;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            BtnCancelar.Click += BtnCancelar_Click;
            // 
            // BtnAdicionar
            // 
            BtnAdicionar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            BtnAdicionar.Location = new System.Drawing.Point(169, 303);
            BtnAdicionar.Name = "BtnAdicionar";
            BtnAdicionar.Size = new System.Drawing.Size(94, 31);
            BtnAdicionar.TabIndex = 6;
            BtnAdicionar.Text = "Adicionar";
            BtnAdicionar.UseVisualStyleBackColor = true;
            BtnAdicionar.Click += BtnAdicionar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 50F);
            label3.Location = new System.Drawing.Point(184, 9);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(252, 76);
            label3.TabIndex = 7;
            label3.Text = "Marcas";
            // 
            // button1
            // 
            button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            button1.Location = new System.Drawing.Point(458, 428);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(161, 70);
            button1.TabIndex = 8;
            button1.Text = "Carros";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // MostrarMarca
            // 
            MostrarMarca.Location = new System.Drawing.Point(12, 444);
            MostrarMarca.Name = "MostrarMarca";
            MostrarMarca.Size = new System.Drawing.Size(171, 38);
            MostrarMarca.TabIndex = 9;
            MostrarMarca.Text = "Administrar marcas";
            MostrarMarca.UseVisualStyleBackColor = true;
            MostrarMarca.Click += MostrarMarca_Click;
            // 
            // TelaMarcas
            // 
            ClientSize = new System.Drawing.Size(631, 510);
            Controls.Add(MostrarMarca);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(BtnAdicionar);
            Controls.Add(BtnCancelar);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Name = "TelaMarcas";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "TelaMarcas";
            Load += TelaMarcas_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BtnCancelar;
        private System.Windows.Forms.Button BtnAdicionar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button MostrarMarca;
    }
}

