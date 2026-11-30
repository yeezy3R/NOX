using System.Windows.Forms;

namespace StockFlow
{
    /// <summary>
    /// Troca de janelas. Antes as janelas eram só escondidas (Hide) e o Login ficava
    /// aberto em segundo plano: ao fechar a janela dos produtos o programa continuava
    /// a correr. Agora a janela anterior é fechada e o programa termina quando
    /// não houver mais janelas abertas.
    /// </summary>
    internal static class Navegacao
    {
        public static void Abrir(Form janela)
        {
            janela.FormClosed += AoFecharJanela;
            janela.Show();
        }

        public static void Trocar(Form atual, Form proxima)
        {
            Abrir(proxima);
            atual.Close();
        }

        private static void AoFecharJanela(object sender, FormClosedEventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f != sender && !f.IsDisposed)
                    return;
            }

            Application.ExitThread();
        }
    }
}
