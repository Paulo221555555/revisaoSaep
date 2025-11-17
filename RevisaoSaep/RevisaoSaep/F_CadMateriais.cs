using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace RevisaoSaep
{
    public partial class F_CadMateriais : Form
    {
        public F_CadMateriais()
        {
            InitializeComponent();
            buscarEstoque();
        }

        string linhaDB = "server=localhost;database=labcontrole_db;uid=root;pwd=''";
        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            buscarNome();
        }

        private void buscarEstoque()
        {
            string sql = @"
             SELECT 
            id AS 'ID',
            nome AS 'Nome do Material',
            tipo AS 'Tipo',
            quantidade AS 'Quantidade Disponível',
            minimo AS 'Quantidade Mínima',
            unidade_medida AS 'Unidade de Medida'
        FROM materiais;
    ";

            using (MySqlConnection conexaoDB = new MySqlConnection(linhaDB))
            {
                try
                {
                    conexaoDB.Open();

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conexaoDB);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dtgDados.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao buscar dados: " + ex.Message);
                }
            }

        }
        private void btnInserir_Click(object sender, EventArgs e)
        {
            cadastrar();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            AtualizarMaterial();
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            DeletarMaterial();
        }

        private void cadastrar()
        {
            string nome = txtNome.Text;
            string minimo = txtMinimo.Text;
            string quantidade = txtQuantidade.Text;
            string tipo = txtTipo.Text;
            string unidadeMedida = txtUnidadeMedida.Text;

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(tipo) ||
                string.IsNullOrEmpty(quantidade) || string.IsNullOrEmpty(minimo) || string.IsNullOrEmpty(unidadeMedida))
            {
                MessageBox.Show("Por favor, preencha todos os campos obrigatórios.");
                return;
            }
            
            MySqlConnection conexao = new MySqlConnection(linhaDB);

            using (conexao)
            {
                string sql = @"
            INSERT INTO materiais (nome, tipo, quantidade, minimo, unidade_medida)
            VALUES (@nome, @tipo, @quantidade, @minimo, @unidadeMedida)
        ";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);

                cmd.Parameters.AddWithValue("@nome", nome);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@quantidade", quantidade);
                cmd.Parameters.AddWithValue("@minimo", minimo);
                cmd.Parameters.AddWithValue("@unidadeMedida", unidadeMedida);
                try
                {
                    conexao.Open();
                    int resultado = cmd.ExecuteNonQuery();

                    MessageBox.Show(resultado > 0 ? "Cadastro efetuado" : "Erro ao cadastrar");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    throw;
                }
            }
            buscarEstoque();
        }
        private void AtualizarMaterial()
        {
            string id = txtId.Text;
            string nome = txtNome.Text;
            string tipo = txtTipo.Text;
            int quantidade = int.Parse(txtQuantidade.Text);
            int minimo = int.Parse(txtMinimo.Text);
            string unidadeMedida = txtUnidadeMedida.Text;

            using (MySqlConnection conexao = new MySqlConnection(linhaDB))
            {
                string sql = "UPDATE materiais " +
                             "SET nome = @nome, tipo = @tipo, quantidade = @quantidade, minimo = @minimo, unidade_medida = @unidade " +
                             "WHERE id = @id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.Parameters.AddWithValue("@quantidade", quantidade);
                    cmd.Parameters.AddWithValue("@minimo", minimo);
                    cmd.Parameters.AddWithValue("@unidade", unidadeMedida);

                    try
                    {
                        conexao.Open();
                        int resultado = cmd.ExecuteNonQuery();

                        MessageBox.Show(resultado > 0 ? "Material atualizado com sucesso!" : "Nenhum registro foi atualizado.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao atualizar: " + ex.Message);
                    }
                }
            }
            buscarEstoque();
        }

        private void DeletarMaterial()
        {
            string id = txtId.Text;

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Informe o ID do material a ser deletado.");
                return;
            }

            using (MySqlConnection conexao = new MySqlConnection(linhaDB))
            {
                string sql = "DELETE FROM materiais WHERE id = @id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        conexao.Open();
                        int resultado = cmd.ExecuteNonQuery();

                        if (resultado > 0)
                        {
                            MessageBox.Show("Material deletado com sucesso!");
                        }
                        else
                        {
                            MessageBox.Show("Nenhum material encontrado com esse ID.");
                        }
                    }
                    catch (MySqlException ex)
                    {
                        if (ex.Number == 1451)
                        {
                            MessageBox.Show("Este material não pode ser deletado porque está relacionado a movimentações.");
                        }
                        else
                        {
                            MessageBox.Show("Erro ao deletar: " + ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro inesperado: " + ex.Message);
                    }
                }
            }
            buscarEstoque();
        }

        private void buscarNome()
        {
            string nome = txtPesquisar.Text;
            if (nome == String.Empty)
            {
                MessageBox.Show("Textbox vazia");
                return;
            }


            using (var conexao = new MySqlConnection(linhaDB))
            {
                string sql = "SELECT * FROM materiais WHERE nome LIKE @nome ";

                var cmd = new MySqlCommand(sql, conexao);
                cmd.Parameters.AddWithValue("@nome", $"%{nome}%");

                var da = new MySqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                dtgDados.DataSource = dt;
            }
        }
    }
}
