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
using NPOI.SS.Formula.Functions;
using Npgsql.Internal;
using NPOI.HSSF.Record;

namespace Teste1
{
    public partial class VisuVeiculo : Form
    {
        private NpgsqlConnection connection;
        public VisuVeiculo()
        {
            InitializeComponent();
        }

        //Carrega os veículos no datagridview (Grid)
        private void CarregarVeiculos()
        {
            try
            {
                string query = "SELECT codigo, modelo, placa, ano, marca FROM veiculo";
                using var command = new NpgsqlCommand(query, connection);
                using var reader = command.ExecuteReader();
                var marcas = new List<(int Codigo, string Modelo, string Placa, int Ano, string Marca)>();

                while (reader.Read())
                {
                    if (!reader.IsDBNull(0) && !reader.IsDBNull(1))
                    {
                        marcas.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetString(4)   ));
                    }
                }

                dataGridView1.Rows.Clear();
                foreach (var marca in marcas)
                {
                    dataGridView1.Rows.Add(marca.Codigo, marca.Modelo, marca.Placa, marca.Ano, marca.Marca);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar marcas do banco de dados: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"Erro ao atualizar marcas do banco de dados: {ex}");
            }
        }

        //Carrega os códigos e campos no combobox
        public void CarregarCod()
        {
            string query = "SELECT codigo FROM veiculo";

            using var command = new NpgsqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            try
            {
                if (comboBox3.Items.Count == 0)
                {
                    comboBox3.Items.Add("modelo");
                    comboBox3.Items.Add("placa");
                    comboBox3.Items.Add("ano");
                    comboBox3.Items.Add("marca");
                }
                else
                {
                    comboBox3.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar os veículos do banco de dados: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"Erro ao carregar os veículos do banco de dados: {ex}");
            }

            try
            {
                comboBox2.Items.Clear();
                comboBox1.Items.Clear();
                while (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                    {
                        comboBox2.Items.Add(reader.GetInt32(0).ToString());
                        comboBox1.Items.Add(reader.GetInt32(0).ToString());
                    }
                }

                if (comboBox2.Items.Count > 0)
                {
                    comboBox2.SelectedIndex = 0;
                }
                if (comboBox1.Items.Count > 0)
                {
                    comboBox1.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar veículos do banco de dados: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"Erro ao carregar veículos do banco de dados: {ex}");
            }
        }

        //Carrega o sql
        private void VisuVeiculo_Load(object sender, EventArgs e)
        {
            string connString = "Host=localhost;Username=postgres;Password=3875;Database=postgres";
            connection = new NpgsqlConnection(connString);
            connection.Open();
            CarregarVeiculos();
            CarregarCod();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //Manda de volta pro veículo
        private void button3_Click(object sender, EventArgs e)
        {
            TelaCarros segundaTela = new();
            segundaTela.Show();
            this.Hide();
        }

        //Confirmar update de campo
        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("O campo de texto não pode estar vazio.");
                System.Diagnostics.Trace.TraceError("O campo de texto não pode estar vazio.");
                return;
            }
            else
            {
                try
                {
                    var UpdateArea = (comboBox3.SelectedItem);
                    var UpdateNum = int.Parse(comboBox1.SelectedItem.ToString());
                    
                    if (comboBox3.SelectedItem.ToString() == "modelo")
                    {
                        string query = "UPDATE veiculo SET modelo = @modelo WHERE codigo = @codigo";

                        using var command = new NpgsqlCommand(query, connection);
                        command.Parameters.AddWithValue("@modelo", textBox1.Text);
                        command.Parameters.AddWithValue("@codigo", UpdateNum);
                        command.ExecuteNonQuery();
                        CarregarVeiculos();
                        CarregarCod();
                        MessageBox.Show($"Código atualizado: {UpdateNum}");
                    }
                    if (comboBox3.SelectedItem.ToString() == "placa")
                    {
                        string query = "UPDATE veiculo SET placa = @placa WHERE codigo = @codigo";

                        using var command = new NpgsqlCommand(query, connection);
                        command.Parameters.AddWithValue("@placa", textBox1.Text);
                        command.Parameters.AddWithValue("@codigo", UpdateNum);
                        command.ExecuteNonQuery();
                        CarregarVeiculos();
                        CarregarCod();
                        MessageBox.Show($"Código atualizado: {UpdateNum}");
                    }
                    if (comboBox3.SelectedItem.ToString() == "ano")
                    {
                        string query = "UPDATE veiculo SET ano = @ano WHERE codigo = @codigo";

                        var conversor = int.TryParse(textBox1.Text, out int anoValue);
                        using var command = new NpgsqlCommand(query, connection);
                        command.Parameters.AddWithValue("@ano", anoValue);
                        command.Parameters.AddWithValue("@codigo", UpdateNum);
                        command.ExecuteNonQuery();
                        CarregarVeiculos();
                        CarregarCod();
                        MessageBox.Show($"Código atualizado: {UpdateNum}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar, verifique as informações inseridas.");
                    System.Diagnostics.Trace.TraceError($"Erro ao atualizar, verifique as informações inseridas. {ex}");
                }
            }
        }

        //Confirmar delete
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (!int.TryParse(comboBox2.SelectedItem.ToString(), out var codigo))
                {
                    MessageBox.Show("Selecione um código válido para excluir.");
                    System.Diagnostics.Trace.TraceError("Selecione um código válido para excluir.");
                    return;
                }

                const string excluirQuery = "DELETE FROM veiculo WHERE codigo = @codigo";
                using var excluirCommand = new NpgsqlCommand(excluirQuery, connection);
                excluirCommand.Parameters.AddWithValue("@codigo", codigo);

                if (excluirCommand.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show($"Nenhum veículo encontrado para o código {codigo}.");
                    System.Diagnostics.Trace.TraceError($"Nenhum veículo encontrado para o código {codigo}.");
                    return;
                }

                CarregarVeiculos();
                CarregarCod();
                MessageBox.Show($"Código deletado: {codigo}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao deletar o veículo: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"Erro ao deletar o veículo: {ex}");
            }
        }
    }
}