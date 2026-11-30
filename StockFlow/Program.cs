using System;
using System.Windows.Forms;

namespace StockFlow
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Remove as cópias das palavras-passe que estavam na tabela INFORegistro
            BaseDados.LimparSenhasDuplicadas();

            // O programa começa no Login e termina quando a última janela for fechada
            Navegacao.Abrir(new Login());
            Application.Run();
        }
    }
}
