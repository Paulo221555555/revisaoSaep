using System;
using System.Security.Principal;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace RevisaoSaep
{
    public partial class F_Login : Form
    {
        public F_Login()
        {
            InitializeComponent();
        }

        string linhaDB = "server=localhost;database=labcontrole_db;uid=root;pwd=''";

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            Logar();
        }

        private void Logar()
        {
            string senha = txtSenha.Text.Trim();
            string login = txtLogin.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha o login e a senha.");
                return;
            }

            using (MySqlConnection conexao = new MySqlConnection(linhaDB))
            {
                string sql = "SELECT * FROM usuarios WHERE login = @login AND senha = @senha";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@senha", senha); 

                try
                {
                    conexao.Open();

                    using (MySqlDataReader leitor = cmd.ExecuteReader())
                    {
                        if (leitor.Read())
                        {
                            F_Principal fp = new F_Principal(leitor["nome"].ToString());
                            fp.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Usuário ou senha incorreto(a).");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao conectar: " + ex.Message);
                }
            }
        }
    }
}
