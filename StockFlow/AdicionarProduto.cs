using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace StockFlow
{
    public partial class AdicionarProduto : Form
    {
        public AdicionarProduto()
        {
            InitializeComponent();
            Tema.PrepararJanela(this);

            // O evento Load já está ligado no Designer (antes estava ligado duas vezes
            // e os produtos eram carregados a dobrar).
            dataGridView1.CellClick += dataGridView1_CellClick;
            txtPesquisa.TextChanged += txtPesquisa_TextChanged;
            btnMostrarTodos.Click += btnMostrarTodos_Click;
            dataGridView1.DataBindingComplete += dataGridView1_DataBindingComplete;
        }

        // Só aspeto: nomes de colunas mais legíveis na grelha
        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            string[,] titulos =
            {
                { "IDProduto", "ID" },
                { "Preco", "Preço" },
                { "Quantidade_Stock", "Quantidade" },
                { "CodigoProduto", "Código" },
                { "StockMinimo", "Stock mínimo" }
            };

            for (int i = 0; i < titulos.GetLength(0); i++)
            {
                DataGridViewColumn coluna = dataGridView1.Columns[titulos[i, 0]];
                if (coluna != null)
                    coluna.HeaderText = titulos[i, 1];
            }

            DataGridViewColumn id = dataGridView1.Columns["IDProduto"];
            if (id != null)
                id.FillWeight = 40;
        }

        // ---------- Ajudas ----------

        // Gera um código aleatório e garante que não existe na BD
        private string GerarCodigoUnico(OleDbConnection conn)
        {
            Random rnd = new Random();

            while (true)
            {
                string codigo = "P" + rnd.Next(100000, 999999).ToString();

                using (OleDbCommand cmd = new OleDbCommand(
                    "SELECT COUNT(*) FROM INFOProduto WHERE CodigoProduto = ?", conn))
                {
                    cmd.Parameters.AddWithValue("?", codigo);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                        return codigo;
                }
            }
        }

        // Verifica se os campos estão preenchidos corretamente
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O nome não pode estar vazio.");
                return false;
            }

            if (!decimal.TryParse(txtPreco.Text, out decimal preco) || preco < 0)
            {
                MessageBox.Show("Preço inválido.");
                return false;
            }

            if (!int.TryParse(txtQtd.Text, out int qtd) || qtd < 0)
            {
                MessageBox.Show("Quantidade inválida.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategoria.Text))
            {
                MessageBox.Show("A categoria não pode estar vazia.");
                return false;
            }

            if (!int.TryParse(txtStockMinimo.Text, out int stockMin) || stockMin < 0)
            {
                MessageBox.Show("Stock mínimo inválido.");
                return false;
            }

            return true;
        }

        // Devolve o ID do produto selecionado na grelha, ou -1 se não houver
        private int IdSelecionado()
        {
            DataGridViewRow row = dataGridView1.CurrentRow;
            if (row == null || row.IsNewRow)
                return -1;

            object valor = row.Cells["IDProduto"].Value;
            if (valor == null || valor == DBNull.Value)
                return -1;

            return Convert.ToInt32(valor);
        }

        private string FotoSelecionada()
        {
            DataGridViewRow row = dataGridView1.CurrentRow;
            if (row == null || row.IsNewRow)
                return "";

            object valor = row.Cells["Foto"].Value;
            return valor == null || valor == DBNull.Value ? "" : valor.ToString();
        }

        private static string Texto(DataGridViewRow row, string coluna)
        {
            object valor = row.Cells[coluna].Value;
            return valor == null || valor == DBNull.Value ? "" : valor.ToString();
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtPreco.Clear();
            txtQtd.Clear();
            txtCategoria.Clear();
            txtStockMinimo.Clear();
            txtNome.Focus();
        }

        // Apaga o ficheiro da foto, mas só se nenhum outro produto o estiver a usar
        private static void ApagarFicheiroFoto(OleDbConnection conn, string foto)
        {
            if (string.IsNullOrWhiteSpace(foto))
                return;

            using (OleDbCommand cmd = new OleDbCommand(
                "SELECT COUNT(*) FROM INFOProduto WHERE Foto = ?", conn))
            {
                cmd.Parameters.AddWithValue("?", foto);
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    return;
            }

            string caminho = Path.Combine(BaseDados.PastaImagens, foto);
            if (File.Exists(caminho))
                File.Delete(caminho);
        }

        // ---------- Carregar ----------

        private void AdicionarProduto_Load(object sender, EventArgs e)
        {
            CarregarProdutos();
        }

        private void CarregarProdutos(string filtro = "", bool apenasStockBaixo = false)
        {
            try
            {
                using (OleDbConnection conn = BaseDados.NovaLigacao())
                {
                    string query = "SELECT * FROM INFOProduto WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(filtro))
                        query += " AND (Nome LIKE ? OR CodigoProduto LIKE ? OR CStr(IDProduto) LIKE ?)";

                    if (apenasStockBaixo)
                        query += " AND Quantidade_Stock < StockMinimo";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(filtro))
                        {
                            string like = "%" + filtro + "%";
                            cmd.Parameters.AddWithValue("?", like);
                            cmd.Parameters.AddWithValue("?", like);
                            cmd.Parameters.AddWithValue("?", like);
                        }

                        DataTable tabela = new DataTable();
                        new OleDbDataAdapter(cmd).Fill(tabela);
                        dataGridView1.DataSource = tabela;
                    }
                }
            }
            catch (Exception ex)
            {
                BaseDados.MostrarErro("carregar os produtos", ex);
            }
        }

        // ---------- Adicionar ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                using (OleDbConnection conn = BaseDados.NovaLigacao())
                {
                    conn.Open();

                    string query = "INSERT INTO INFOProduto " +
                                   "(Nome, Preco, Quantidade_Stock, CodigoProduto, Categoria, StockMinimo, Foto, Ativo) " +
                                   "VALUES (?, ?, ?, ?, ?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", txtNome.Text.Trim());
                        cmd.Parameters.Add("?", OleDbType.Currency).Value = decimal.Parse(txtPreco.Text);
                        cmd.Parameters.AddWithValue("?", int.Parse(txtQtd.Text));
                        cmd.Parameters.AddWithValue("?", GerarCodigoUnico(conn));
                        cmd.Parameters.AddWithValue("?", txtCategoria.Text.Trim());
                        cmd.Parameters.AddWithValue("?", int.Parse(txtStockMinimo.Text));
                        // Um produto novo começa sem foto (antes herdava a foto do último produto clicado)
                        cmd.Parameters.AddWithValue("?", "");
                        cmd.Parameters.AddWithValue("?", true);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                BaseDados.MostrarErro("adicionar o produto", ex);
                return;
            }

            CarregarProdutos(txtPesquisa.Text);
            LimparCampos();
        }

        // Quando clicas numa linha, carrega os dados nos TextBox
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            txtNome.Text = Texto(row, "Nome");
            txtPreco.Text = Texto(row, "Preco");
            txtQtd.Text = Texto(row, "Quantidade_Stock");
            txtCategoria.Text = Texto(row, "Categoria");
            txtStockMinimo.Text = Texto(row, "StockMinimo");
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            CarregarProdutos(txtPesquisa.Text);
        }

        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtPesquisa.Clear();
            CarregarProdutos();
        }

        // ---------- Apagar ----------

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            int id = IdSelecionado();
            if (id < 0)
            {
                MessageBox.Show("Seleciona um produto primeiro.");
                return;
            }

            string nome = Texto(dataGridView1.CurrentRow, "Nome");
            string foto = FotoSelecionada();

            DialogResult confirmacao = MessageBox.Show(
                "Tens a certeza que queres apagar o produto \"" + nome + "\"?\nEsta ação não pode ser desfeita.",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmacao != DialogResult.Yes) return;

            try
            {
                using (OleDbConnection conn = BaseDados.NovaLigacao())
                {
                    conn.Open();

                    using (OleDbCommand cmd = new OleDbCommand("DELETE FROM INFOProduto WHERE IDProduto = ?", conn))
                    {
                        cmd.Parameters.AddWithValue("?", id);
                        cmd.ExecuteNonQuery();
                    }

                    ApagarFicheiroFoto(conn, foto);
                }
            }
            catch (Exception ex)
            {
                BaseDados.MostrarErro("apagar o produto", ex);
                return;
            }

            CarregarProdutos(txtPesquisa.Text);
            LimparCampos();
        }

        // ---------- Editar ----------

        // Atualiza o produto selecionado com os dados dos TextBox
        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            int id = IdSelecionado();
            if (id < 0)
            {
                MessageBox.Show("Seleciona um produto primeiro.");
                return;
            }

            if (!ValidarCampos()) return;

            try
            {
                using (OleDbConnection conn = BaseDados.NovaLigacao())
                {
                    conn.Open();

                    // O código do produto (CodigoProduto) e a foto NÃO são alterados aqui.
                    // Antes era gerado um código novo sempre que se editava o produto.
                    string query = "UPDATE INFOProduto SET " +
                                   "Nome = ?, Preco = ?, Quantidade_Stock = ?, Categoria = ?, StockMinimo = ? " +
                                   "WHERE IDProduto = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", txtNome.Text.Trim());
                        cmd.Parameters.Add("?", OleDbType.Currency).Value = decimal.Parse(txtPreco.Text);
                        cmd.Parameters.AddWithValue("?", int.Parse(txtQtd.Text));
                        cmd.Parameters.AddWithValue("?", txtCategoria.Text.Trim());
                        cmd.Parameters.AddWithValue("?", int.Parse(txtStockMinimo.Text));
                        cmd.Parameters.AddWithValue("?", id);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                BaseDados.MostrarErro("guardar as alterações", ex);
                return;
            }

            CarregarProdutos(txtPesquisa.Text);
        }

        private void btnStockBaixo_Click_1(object sender, EventArgs e)
        {
            CarregarProdutos(txtPesquisa.Text, true);
        }

        // ---------- Fotos ----------

        private void btnAlterarFoto_Click_1(object sender, EventArgs e)
        {
            int id = IdSelecionado();
            if (id < 0)
            {
                MessageBox.Show("Seleciona um produto primeiro.");
                return;
            }

            string fotoAntiga = FotoSelecionada();

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    // Nome único: duas fotos com o mesmo nome já não se substituem uma à outra
                    string nomeFicheiro = "produto_" + id + "_" + Guid.NewGuid().ToString("N").Substring(0, 8) +
                                          Path.GetExtension(ofd.FileName).ToLowerInvariant();

                    File.Copy(ofd.FileName, Path.Combine(BaseDados.PastaImagens, nomeFicheiro));

                    using (OleDbConnection conn = BaseDados.NovaLigacao())
                    {
                        conn.Open();

                        using (OleDbCommand cmd = new OleDbCommand(
                            "UPDATE INFOProduto SET Foto = ? WHERE IDProduto = ?", conn))
                        {
                            cmd.Parameters.AddWithValue("?", nomeFicheiro);
                            cmd.Parameters.AddWithValue("?", id);
                            cmd.ExecuteNonQuery();
                        }

                        ApagarFicheiroFoto(conn, fotoAntiga);
                    }
                }
                catch (Exception ex)
                {
                    BaseDados.MostrarErro("alterar a foto", ex);
                    return;
                }
            }

            CarregarProdutos(txtPesquisa.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Voltar ao Login (fecha esta janela)
            Navegacao.Trocar(this, new Login());
        }

        // Apagar a foto colocada
        private void btnApagarFoto_Click(object sender, EventArgs e)
        {
            int id = IdSelecionado();
            if (id < 0)
            {
                MessageBox.Show("Seleciona um produto primeiro.");
                return;
            }

            string foto = FotoSelecionada();
            if (string.IsNullOrWhiteSpace(foto))
            {
                MessageBox.Show("Este produto não tem foto.");
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                "Tens a certeza que queres apagar a foto deste produto?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmacao != DialogResult.Yes) return;

            try
            {
                using (OleDbConnection conn = BaseDados.NovaLigacao())
                {
                    conn.Open();

                    using (OleDbCommand cmd = new OleDbCommand(
                        "UPDATE INFOProduto SET Foto = ? WHERE IDProduto = ?", conn))
                    {
                        cmd.Parameters.AddWithValue("?", "");
                        cmd.Parameters.AddWithValue("?", id);
                        cmd.ExecuteNonQuery();
                    }

                    ApagarFicheiroFoto(conn, foto);
                }
            }
            catch (Exception ex)
            {
                BaseDados.MostrarErro("apagar a foto", ex);
                return;
            }

            MessageBox.Show("Foto apagada com sucesso.");
            CarregarProdutos(txtPesquisa.Text);
        }

        // Ver a foto de perto
        private void btnVerFoto_Click(object sender, EventArgs e)
        {
            if (IdSelecionado() < 0)
            {
                MessageBox.Show("Seleciona um produto primeiro.");
                return;
            }

            string foto = FotoSelecionada();
            if (string.IsNullOrWhiteSpace(foto))
            {
                MessageBox.Show("Este produto não tem foto.");
                return;
            }

            string caminhoCompleto = Path.Combine(BaseDados.PastaImagens, foto);

            if (!File.Exists(caminhoCompleto))
            {
                MessageBox.Show("Ficheiro não encontrado:\n" + caminhoCompleto);
                return;
            }

            try
            {
                System.Drawing.Image imagem;

                // Lê para memória para não deixar o ficheiro bloqueado
                using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(caminhoCompleto)))
                using (System.Drawing.Image temp = System.Drawing.Image.FromStream(ms))
                {
                    imagem = new System.Drawing.Bitmap(temp);
                }

                using (Form janela = new Form())
                {
                    janela.Text = "Foto do Produto";
                    janela.Size = new System.Drawing.Size(500, 500);
                    janela.StartPosition = FormStartPosition.CenterScreen;
                    janela.FormBorderStyle = FormBorderStyle.FixedDialog;
                    janela.MaximizeBox = false;
                    janela.MinimizeBox = false;
                    janela.BackColor = Tema.Fundo;

                    PictureBox pb = new PictureBox();
                    pb.Dock = DockStyle.Fill;
                    pb.SizeMode = PictureBoxSizeMode.Zoom;
                    pb.Image = imagem;

                    janela.Controls.Add(pb);
                    janela.ShowDialog(this);
                }

                imagem.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao abrir a imagem:\n" + ex.Message);
            }
        }
    }
}
