using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace StockFlow
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            Tema.PrepararJanela(this);
        }

        private void lblUserName_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void Login_Load(object sender, EventArgs e)
        {
            // Esconder a senha
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Preencha o utilizador e a palavra-passe!");
                return;
            }

            try
            {
                using (OleDbConnection conn = BaseDados.NovaLigacao())
                {
                    conn.Open();

                    string guardada = null;

                    // 'Password' é palavra reservada no Access, por isso usamos [Password]
                    using (OleDbCommand cmd = new OleDbCommand(
                        "SELECT [Password] FROM INFOLogin WHERE Username = ? AND Ativo = True", conn))
                    {
                        cmd.Parameters.AddWithValue("?", username);
                        object resultado = cmd.ExecuteScalar();
                        if (resultado != null && resultado != DBNull.Value)
                            guardada = resultado.ToString();
                    }

                    if (!Senhas.Verificar(password, guardada))
                    {
                        MessageBox.Show("Utilizador ou palavra-passe incorretos!");
                        return;
                    }

                    // Conta antiga com a palavra-passe em texto simples: converte agora
                    if (!Senhas.EstaProtegida(guardada))
                    {
                        using (OleDbCommand upd = new OleDbCommand(
                            "UPDATE INFOLogin SET [Password] = ? WHERE Username = ?", conn))
                        {
                            upd.Parameters.AddWithValue("?", Senhas.Gerar(password));
                            upd.Parameters.AddWithValue("?", username);
                            upd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                BaseDados.MostrarErro("entrar", ex);
                return;
            }

            MessageBox.Show("Login com sucesso!");
            Navegacao.Trocar(this, new AdicionarProduto());
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Navegacao.Trocar(this, new Registro());
        }
    }
}
