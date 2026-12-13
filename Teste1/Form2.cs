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
    public partial class TelaCarros : Form
    {
        private NpgsqlConnection connection;

        public TelaCarros()
        {
            InitializeComponent();
        }

        //Carrega SQL
        private void Form2_Load(object sender, EventArgs e)
        {
            string connString = "Host=localhost;Username=postgres;Password=3875;Database=postgres";
            connection = new NpgsqlConnection(connString);
            connection.Open();
            CarregarMarcas();
        }

        //Carrega as marcas no combobox
        private void CarregarMarcas()
        {
            try
            {
                string query = "SELECT nome FROM marca";
                using var command = new NpgsqlCommand(query, connection);
                using var reader = command.ExecuteReader();

                try
                {
                    comboBox1.Items.Clear();
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                        {
                            comboBox1.Items.Add(reader.GetString(0));
                        }
                    }

                    if (comboBox1.Items.Count > 0)
                    {
                        comboBox1.SelectedIndex = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao carregar marcas do banco de dados: {ex.Message}");
                    System.Diagnostics.Trace.TraceError($"Erro ao carregar marcas do banco de dados: {ex}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao conectar ao banco de dados: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"Erro ao conectar ao banco de dados: {ex}");
            }
        }

        //Adiciona os treco no sql
        private void BtnAdicionar_Carro_Click(object sender, EventArgs e)
        {
            string modelo = textBox1.Text;
            string placa = textBox2.Text;
            int ano = (int)numericUpDown1.Value;
            string marca = comboBox1.SelectedItem?.ToString();

            // Verifica o tamanho do ano
            if (ano < 1950 & placa.Length >= 7 & modelo.Length >= 0 & comboBox1.SelectedIndex >= 0)
            {
                MessageBox.Show("Dados inválidos.");
                System.Diagnostics.Trace.TraceError("Dados inválidos.");
                return;
            }

            try
            {
                string query = "INSERT INTO veiculo (placa,modelo,ano,marca) VALUES (@placa,@modelo,@ano,@marca)";
                using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("@placa", placa);
                command.Parameters.AddWithValue("@modelo", modelo);
                command.Parameters.AddWithValue("@ano", ano);
                command.Parameters.AddWithValue("@marca", marca);
                command.ExecuteNonQuery();
                MessageBox.Show("Veículo registrado com sucesso!");
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao registrar o veículo: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"Erro ao registrar o veículo: {ex}");
            }
        }

        // Muda de tela pras marcas
        private void button1_Click(object sender, EventArgs e)
        {
            TelaMarcas segundaTela = new();
            segundaTela.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        // Muda de tela pra veículo
        private void button2_Click(object sender, EventArgs e)
        {
            VisuVeiculo segundaTela = new();
            segundaTela.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
