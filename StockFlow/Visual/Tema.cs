using System.Drawing;
using System.Windows.Forms;

namespace StockFlow
{
    /// <summary>
    /// Sistema de design do NOX: todas as cores, letras e medidas num só sítio.
    /// Para mudar o aspeto da aplicação inteira, muda os valores aqui.
    ///
    /// Identidade: fundo quase preto, prata (como o logótipo NOX), títulos
    /// em "Perpetua Titling MT" e o resto em "Segoe UI".
    /// </summary>
    internal static class Tema
    {
        // ---------- Cores ----------

        // Fundos
        public static readonly Color Fundo = Color.FromArgb(11, 11, 13);          // fundo das janelas
        public static readonly Color Superficie = Color.FromArgb(18, 18, 21);     // painéis / cartões
        public static readonly Color SuperficieAlta = Color.FromArgb(26, 26, 30); // cabeçalhos, linhas alternadas
        public static readonly Color Campo = Color.FromArgb(22, 22, 26);          // caixas de texto

        // Linhas
        public static readonly Color Borda = Color.FromArgb(52, 52, 58);
        public static readonly Color BordaForte = Color.FromArgb(96, 96, 104);

        // Texto
        public static readonly Color Texto = Color.FromArgb(232, 232, 236);
        public static readonly Color TextoSuave = Color.FromArgb(160, 160, 168);
        public static readonly Color TextoFraco = Color.FromArgb(112, 112, 120);

        // Prata (cor de destaque, igual ao logótipo)
        public static readonly Color Prata = Color.FromArgb(206, 206, 212);
        public static readonly Color PrataClara = Color.FromArgb(236, 236, 240);
        public static readonly Color PrataEscura = Color.FromArgb(168, 168, 176);

        // Ações perigosas (apagar)
        public static readonly Color Perigo = Color.FromArgb(224, 104, 104);
        public static readonly Color PerigoFundo = Color.FromArgb(40, 20, 22);

        // Seleção na grelha
        public static readonly Color Selecao = Color.FromArgb(58, 58, 66);

        // ---------- Letras ----------

        public const string FamiliaTitulos = "Perpetua Titling MT";
        public const string FamiliaTexto = "Segoe UI";

        public static readonly Font FonteTitulo = new Font(FamiliaTitulos, 22F, FontStyle.Bold);
        public static readonly Font FonteSecao = new Font(FamiliaTitulos, 12F, FontStyle.Bold);
        public static readonly Font FonteEtiqueta = new Font(FamiliaTexto, 9F, FontStyle.Bold);
        public static readonly Font FonteAjuda = new Font(FamiliaTexto, 8.25F);
        public static readonly Font FonteNormal = new Font(FamiliaTexto, 10F);
        public static readonly Font FonteCampo = new Font(FamiliaTexto, 11F);
        public static readonly Font FonteBotao = new Font("Segoe UI Semibold", 10F);
        public static readonly Font FonteGrelha = new Font(FamiliaTexto, 9.75F);
        public static readonly Font FonteGrelhaCabecalho = new Font("Segoe UI Semibold", 9.75F);

        // ---------- Medidas ----------

        public const int Raio = 6;          // cantos arredondados dos botões
        public const int Margem = 24;       // distância às bordas da janela
        public const int Espaco = 8;        // espaço entre elementos
        public const int AlturaBotao = 38;

        // ---------- Aplicar ----------

        /// <summary>
        /// Chamado no construtor de cada janela, depois do InitializeComponent.
        /// Garante o fundo e estiliza as grelhas (DataGridView).
        /// </summary>
        public static void PrepararJanela(Form janela)
        {
            janela.BackColor = Fundo;
            janela.ForeColor = Texto;
            EstilizarDentro(janela);
        }

        // Os controlos são os normais do Visual Studio (Button, TextBox, Label...).
        // O estilo escolhe-se na propriedade Tag:
        //   Botões:  "Principal", "Secundario" (por omissão) ou "Perigo"
        //   Labels:  "Titulo", "Secao", "Campo" (por omissão), "Ajuda" ou "Texto"
        private static void EstilizarDentro(Control pai)
        {
            foreach (Control c in pai.Controls)
            {
                if (c is DataGridView)
                    EstilizarGrelha((DataGridView)c);
                else if (c is Button)
                    EstilizarBotao((Button)c);
                else if (c is TextBox)
                    EstilizarCaixaTexto((TextBox)c);
                else if (c is Label)
                    EstilizarEtiqueta((Label)c);

                if (c.HasChildren)
                    EstilizarDentro(c);
            }
        }

        public static void EstilizarBotao(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;
            b.Font = FonteBotao;
            PintorBotao.Ligar(b);
        }

        public static void EstilizarCaixaTexto(TextBox t)
        {
            t.BorderStyle = BorderStyle.FixedSingle;
            t.BackColor = Campo;
            t.ForeColor = Texto;
            t.Font = FonteCampo;
        }

        public static void EstilizarEtiqueta(Label l)
        {
            l.BackColor = Color.Transparent;
            switch (l.Tag as string)
            {
                case "Titulo": l.Font = FonteTitulo; l.ForeColor = PrataClara; break;
                case "Secao": l.Font = FonteSecao; l.ForeColor = Prata; break;
                case "Ajuda": l.Font = FonteAjuda; l.ForeColor = TextoFraco; break;
                case "Texto": l.Font = FonteNormal; l.ForeColor = Texto; break;
                default: l.Font = FonteEtiqueta; l.ForeColor = TextoSuave; break;
            }
        }

        public static void EstilizarGrelha(DataGridView g)
        {
            g.BackgroundColor = Superficie;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Borda;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.EnableHeadersVisualStyles = false;

            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersDefaultCellStyle.BackColor = SuperficieAlta;
            g.ColumnHeadersDefaultCellStyle.ForeColor = TextoSuave;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = SuperficieAlta;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextoSuave;
            g.ColumnHeadersDefaultCellStyle.Font = FonteGrelhaCabecalho;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            g.DefaultCellStyle.BackColor = Superficie;
            g.DefaultCellStyle.ForeColor = Texto;
            g.DefaultCellStyle.SelectionBackColor = Selecao;
            g.DefaultCellStyle.SelectionForeColor = PrataClara;
            g.DefaultCellStyle.Font = FonteGrelha;
            g.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(21, 21, 25);

            g.RowTemplate.Height = 32;
        }
    }
}
