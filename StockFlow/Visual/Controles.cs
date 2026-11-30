using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StockFlow
{
    /// <summary>
    /// Desenha um Button normal com o visual NOX: cantos arredondados e
    /// efeito ao passar o rato / carregar. Usa só controlos normais do
    /// Visual Studio, por isso o Designer abre sempre os forms.
    /// O estilo vem da propriedade Tag do botão: "Principal", "Secundario" ou "Perigo".
    /// </summary>
    internal sealed class PintorBotao
    {
        private readonly Button botao;
        private bool rato;
        private bool premido;

        private PintorBotao(Button botao)
        {
            this.botao = botao;

            botao.MouseEnter += (s, e) => { rato = true; botao.Invalidate(); };
            botao.MouseLeave += (s, e) => { rato = false; premido = false; botao.Invalidate(); };
            botao.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { premido = true; botao.Invalidate(); } };
            botao.MouseUp += (s, e) => { premido = false; botao.Invalidate(); };
            botao.EnabledChanged += (s, e) => botao.Invalidate();
            botao.GotFocus += (s, e) => botao.Invalidate();
            botao.LostFocus += (s, e) => botao.Invalidate();
            botao.TextChanged += (s, e) => botao.Invalidate();
            botao.Paint += Pintar;
        }

        public static void Ligar(Button botao)
        {
            // Evita ligar duas vezes ao mesmo botão
            if (botao.AccessibleDescription == "nox")
                return;
            botao.AccessibleDescription = "nox";
            new PintorBotao(botao);
        }

        private string Estilo
        {
            get { return botao.Tag as string ?? "Secundario"; }
        }

        private void Pintar(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            PintarFundoDoPai(g);

            Color fundo, borda, texto;
            Cores(out fundo, out borda, out texto);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, botao.Width - 1, botao.Height - 1);

            using (GraphicsPath caminho = Arredondado(r, Tema.Raio))
            {
                using (SolidBrush pincel = new SolidBrush(fundo))
                    g.FillPath(pincel, caminho);

                bool foco = botao.Focused && botao.Enabled;
                using (Pen caneta = new Pen(foco ? Tema.PrataClara : borda, foco ? 2f : 1f))
                    g.DrawPath(caneta, caminho);
            }

            TextRenderer.DrawText(g, botao.Text, botao.Font, botao.ClientRectangle, texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }

        private void Cores(out Color fundo, out Color borda, out Color texto)
        {
            if (!botao.Enabled)
            {
                fundo = Tema.Superficie;
                borda = Tema.Borda;
                texto = Tema.TextoFraco;
                return;
            }

            switch (Estilo)
            {
                case "Principal":
                    fundo = premido ? Tema.PrataEscura : rato ? Tema.PrataClara : Tema.Prata;
                    borda = fundo;
                    texto = Tema.Fundo;
                    break;

                case "Perigo":
                    fundo = premido ? Color.FromArgb(64, 28, 30) : rato ? Tema.PerigoFundo : Tema.Superficie;
                    borda = Tema.Perigo;
                    texto = Tema.Perigo;
                    break;

                default: // Secundario
                    fundo = premido ? Tema.Selecao : rato ? Tema.SuperficieAlta : Tema.Superficie;
                    borda = rato ? Tema.Prata : Tema.BordaForte;
                    texto = rato ? Tema.PrataClara : Tema.Texto;
                    break;
            }
        }

        // Pinta o que está por trás do botão para os cantos arredondados ficarem limpos
        private void PintarFundoDoPai(Graphics g)
        {
            Control pai = botao.Parent;
            g.Clear(pai != null ? pai.BackColor : Tema.Fundo);

            if (pai != null && pai.BackgroundImage != null && pai.BackgroundImageLayout == ImageLayout.Stretch)
            {
                Rectangle area = new Rectangle(-botao.Left, -botao.Top, pai.ClientSize.Width, pai.ClientSize.Height);
                g.DrawImage(pai.BackgroundImage, area);
            }
        }

        private static GraphicsPath Arredondado(Rectangle r, int raio)
        {
            int d = raio * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
