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
    public partial class VisuMarca : Form
    {
        private NpgsqlConnection connection;

        public VisuMarca()
        {
            InitializeComponent();
        }

        //Carrega a tabela marca no datagridview (Grid)
        private void CarregarMarcas()
        {
            try
            {
                string query = "SELECT codigo, nome FROM marca";
                using var command = new NpgsqlCommand(query, connection);
                using var reader = command.ExecuteReader();
                var marcas = new List<(int Codigo, string Nome)>();

                while (reader.Read())
                {
                    if (!reader.IsDBNull(0) && !reader.IsDBNull(1))
                    {
                        marcas.Add((reader.GetInt32(0), reader.GetString(1)));
                    }
                }

                dataGridView1.Rows.Clear();
                foreach (var marca in marcas)
                {
                    dataGridView1.Rows.Add(marca.Codigo, marca.Nome);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar marcas do banco de dados: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"Erro ao atualizar marcas do banco de dados: {ex}");
            }
        }

        //Carrega os códigos da  tabela marca nos combobox
        public void CarregarCod()
        {
            string query = "SELECT codigo FROM marca";

            using var command = new NpgsqlCommand(query, connection);
            using var reader = command.ExecuteReader();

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
                MessageBox.Show($"Erro ao carregar marcas do banco de dados: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"Erro ao carregar marcas do banco de dados: {ex}");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //Carrega o sql
        private void VisuMarca_Load_1(object sender, EventArgs e)
        {
            string connString = "Host=localhost;Username=postgres;Password=3875;Database=postgres";
            connection = new NpgsqlConnection(connString);
            connection.Open();
            CarregarMarcas();
            CarregarCod();
        }

        //confirmar delete
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Selecione um código válido para excluir.");
                System.Diagnostics.Trace.TraceError("Selecione um código válido para excluir.");
                return;
            }

            try
            {
                //Verifica se tá vazio
                if (!int.TryParse(comboBox2.SelectedItem.ToString(), out var codigo))
                {
                    MessageBox.Show("Selecione um código válido para excluir.");
                    System.Diagnostics.Trace.TraceError("Selecione um código válido para excluir.");
                    return;
                }   

                //Pega o nome da marca de acordo com o código selecionado
                var linhaMarca = dataGridView1.Rows.Cast<DataGridViewRow>().FirstOrDefault(row => !row.IsNewRow && 
                int.TryParse(Convert.ToString(row.Cells[0].Value), out var codigoLinha) && codigoLinha == codigo);

                //Verifica se o nome existe
                var nomeMarca = Convert.ToString(linhaMarca.Cells[1].Value);
                if (string.IsNullOrWhiteSpace(nomeMarca))
                {
                    MessageBox.Show("Não foi possível obter o nome da marca selecionada.");
                    System.Diagnostics.Trace.TraceError("Não foi possível obter o nome da marca selecionada.");
                    return;
                }

                const string verificarUsoQuery = "SELECT EXISTS (SELECT 1 FROM veiculo WHERE marca = @marca)";
                using (var verificarUsoCommand = new NpgsqlCommand(verificarUsoQuery, connection))
                {
                    verificarUsoCommand.Parameters.AddWithValue("@marca", nomeMarca);
                    if (Convert.ToBoolean(verificarUsoCommand.ExecuteScalar()))
                    {
                        MessageBox.Show($"A marca {nomeMarca} está sendo usada por um veículo e não pode ser excluída.");
                        System.Diagnostics.Trace.TraceError($"A marca {nomeMarca} está sendo usada por um veículo e não pode ser excluída.");
                        return;
                    }
                }

                const string excluirQuery = "DELETE FROM marca WHERE codigo = @codigo";
                using var excluirCommand = new NpgsqlCommand(excluirQuery, connection);
                excluirCommand.Parameters.AddWithValue("@codigo", codigo);

                if (excluirCommand.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show($"Nenhuma marca encontrada para o código {codigo}.");
                    System.Diagnostics.Trace.TraceError($"Nenhuma marca encontrada para o código {codigo}.");
                    return;
                }

                CarregarMarcas();
                CarregarCod();
                MessageBox.Show($"Código deletado: {codigo}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao deletar a marca: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"Erro ao deletar a marca: {ex}");
            }
        }

        //confirmar update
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
                    var UpdateNum = int.Parse(comboBox1.SelectedItem.ToString());

                    string query = "UPDATE marca SET nome = @nome WHERE codigo = @codigo";

                    using var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@nome", textBox1.Text);
                    command.Parameters.AddWithValue("@codigo", UpdateNum);
                    command.ExecuteNonQuery();
                    CarregarMarcas();
                    CarregarCod();
                    MessageBox.Show($"Código atualizado: {UpdateNum}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar, verifique se o código existe.");
                    System.Diagnostics.Trace.TraceError($"Erro ao atualizar, verifique se o código existe. {ex}");
                }
            }
        }

        //Manda pra tela das marcas
        private void button3_Click(object sender, EventArgs e)
        {
            TelaMarcas segundaTela = new();
            segundaTela.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
