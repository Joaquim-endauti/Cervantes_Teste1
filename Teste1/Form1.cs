using System;
using Npgsql;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Teste1
{
    public partial class TelaMarcas : Form
    {
        private NpgsqlConnection connection;

        public TelaMarcas()
        {
            InitializeComponent();
        }

        //Carrega e fala se tá conectado
        private void TelaMarcas_Load(object sender, EventArgs e)
        {
            string connString = "Host=localhost;Username=postgres;Password=3875;Database=postgres";
            connection = new NpgsqlConnection(connString);

            try
            {
                connection.Open();
                MessageBox.Show("Conexão bem-sucedida ao banco de dados PostgreSQL.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao conectar ao banco de dados: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"Erro ao conectar ao banco de dados: {ex}");
            }
        }

        // Adiciona uma nova marca ao sql
        private void BtnAdicionar_Click(object sender, EventArgs e)
        {
            string NomeMarca = textBox2.Text;
            if (!TamanhoTextoMarca(NomeMarca))
            {
                MessageBox.Show("Nome inválido ou inexistente.");
                System.Diagnostics.Trace.TraceError("Nome inválido ou inexistente.");
                return;
            }

            try
            {
                string query = "INSERT INTO marca (nome) VALUES (@nome)";
                using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("@nome", NomeMarca);
                command.ExecuteNonQuery();
                MessageBox.Show("Registrado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao registrar a marca: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"Erro ao registrar a marca: {ex}");
            }
        }

        // Esvazia
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            textBox2.Text = string.Empty;
        }

        //Verifica tamanho do texto (meio inútil)
        private bool TamanhoTextoMarca(string input)
        {
            return input.Length > 0;
        }

        //Manda pra tela dos carros
        private void button1_Click(object sender, EventArgs e)
        {
            TelaCarros segundaTela = new();
            segundaTela.Show();
            this.Hide();
        }

        //Mostra as marca tudo
        private void MostrarMarca_Click(object sender, EventArgs e)
        {
            VisuMarca terceiraTela = new();
            terceiraTela.Show();
            this.Hide();
        }
    }
}
