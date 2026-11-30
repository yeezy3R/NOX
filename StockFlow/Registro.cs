using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace StockFlow
{
    public partial class Registro : Form
    {
        public Registro()
        {
            InitializeComponent();
            Tema.PrepararJanela(this);

            // Configura os campos de senha para mostrar asteriscos (*)
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
        }

        private void LoginCompleto_Load(object sender, EventArgs e)
        {
        }

        private static bool UtilizadorExiste(OleDbConnection conn, OleDbTransaction trans, string tabela, string user)
        {
            using (OleDbCommand cmd = new OleDbCommand(
                "SELECT COUNT(*) FROM " + tabela + " WHERE Username = ?", conn, trans))
            {
                cmd.Parameters.AddWithValue("?", user);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private void btnContinuar_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();
            string confirm = txtConfirmPassword.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(confirm))
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            if (pass != confirm)
            {
                MessageBox.Show("As palavras-passe não coincidem!");
                return;
            }

            try
            {
                using (OleDbConnection conn = BaseDados.NovaLigacao())
                {
                    conn.Open();
                    using (OleDbTransaction trans = conn.BeginTransaction())
                    {
                        // 1. Verificar se já existe (nas duas tabelas)
                        if (UtilizadorExiste(conn, trans, "INFOLogin", user) ||
                            UtilizadorExiste(conn, trans, "INFORegistro", user))
                        {
                            MessageBox.Show("Esse utilizador já existe!");
                            return;
                        }

                        // 2. INFORegistro guarda só os dados pessoais (sem palavra-passe)
                        using (OleDbCommand cmdInsert = new OleDbCommand(
                            "INSERT INTO INFORegistro (Username) VALUES (?)", conn, trans))
                        {
                            cmdInsert.Parameters.AddWithValue("?", user);
                            cmdInsert.ExecuteNonQuery();
                        }

                        // 3. INFOLogin guarda a palavra-passe protegida (hash)
                        using (OleDbCommand cmdLog = new OleDbCommand(
                            "INSERT INTO INFOLogin (Username, [Password], Ativo) VALUES (?, ?, ?)", conn, trans))
                        {
                            cmdLog.Parameters.AddWithValue("?", user);
                            cmdLog.Parameters.AddWithValue("?", Senhas.Gerar(pass));
                            cmdLog.Parameters.AddWithValue("?", true);
                            cmdLog.ExecuteNonQuery();
                        }

                        trans.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                // Se algo falhar antes do Commit, a transação é desfeita automaticamente
                BaseDados.MostrarErro("criar a conta", ex);
                return;
            }

            MessageBox.Show("Utilizador criado! Agora, complete o seu perfil.", "Sucesso");
            Navegacao.Trocar(this, new DadosPessoais(user));
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Navegacao.Trocar(this, new Login());
        }
    }
}
