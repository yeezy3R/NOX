using System;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace StockFlow
{
    /// <summary>
    /// Sítio único onde está a base de dados e as fotos.
    /// Antes havia uma cópia da BD em bin\Debug, bin\x86\Debug e bin\x64\Debug,
    /// e os dados "desapareciam" quando se mudava de plataforma no Visual Studio.
    /// Agora a BD fica sempre em StockFlow\Dados\DB_StockFlow.accdb.
    /// </summary>
    internal static class BaseDados
    {
        public const string NomeFicheiro = "DB_StockFlow.accdb";

        private static string pastaDados;

        public static string PastaDados
        {
            get
            {
                if (pastaDados == null)
                    pastaDados = EncontrarPastaDados();
                return pastaDados;
            }
        }

        public static string CaminhoBD
        {
            get { return Path.Combine(PastaDados, NomeFicheiro); }
        }

        public static string PastaImagens
        {
            get
            {
                string pasta = Path.Combine(PastaDados, "ImagensProdutos");
                Directory.CreateDirectory(pasta);
                return pasta;
            }
        }

        public static string ConnectionString
        {
            get { return "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + CaminhoBD + ";"; }
        }

        public static OleDbConnection NovaLigacao()
        {
            if (!File.Exists(CaminhoBD))
                throw new FileNotFoundException("Não encontrei a base de dados em:\n" + CaminhoBD, CaminhoBD);

            return new OleDbConnection(ConnectionString);
        }

        // Procura a pasta "Dados" a partir da pasta do .exe, a subir até 5 níveis.
        // bin\x64\Debug -> sobe 3 níveis e encontra StockFlow\Dados.
        // Numa instalação final basta pôr a pasta Dados ao lado do .exe.
        private static string EncontrarPastaDados()
        {
            DirectoryInfo dir = new DirectoryInfo(Application.StartupPath);

            for (int i = 0; i < 5 && dir != null; i++, dir = dir.Parent)
            {
                string candidata = Path.Combine(dir.FullName, "Dados");
                if (File.Exists(Path.Combine(candidata, NomeFicheiro)))
                    return candidata;
            }

            return Path.Combine(Application.StartupPath, "Dados");
        }

        /// <summary>Mensagem de erro em português e com a solução, quando se conhece.</summary>
        public static string MensagemErro(Exception ex)
        {
            if (ex is InvalidOperationException && ex.Message.Contains("OLEDB"))
            {
                string bits = Environment.Is64BitProcess ? "64" : "32";
                string outra = Environment.Is64BitProcess ? "x86" : "x64";
                return "O programa está a correr em " + bits + " bits, mas o Access (Microsoft ACE OLEDB) " +
                       "dessa versão não está instalado neste PC.\n\n" +
                       "Solução: no Visual Studio, muda a plataforma na barra de cima para " + outra +
                       " e volta a correr.\n" +
                       "Se não resultar, instala o \"Microsoft Access Database Engine 2016 Redistributable\" de " +
                       bits + " bits.";
            }

            if (ex is FileNotFoundException)
                return ex.Message;

            return ex.Message;
        }

        public static void MostrarErro(string acao, Exception ex)
        {
            MessageBox.Show("Não foi possível " + acao + ".\n\n" + MensagemErro(ex),
                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// A palavra-passe ficava guardada também na tabela INFORegistro, em texto simples.
        /// Só a INFOLogin precisa dela, por isso apagamos a cópia da INFORegistro.
        /// </summary>
        public static void LimparSenhasDuplicadas()
        {
            try
            {
                using (OleDbConnection conn = NovaLigacao())
                using (OleDbCommand cmd = new OleDbCommand(
                    "UPDATE INFORegistro SET [Password] = NULL WHERE [Password] IS NOT NULL", conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Não é crítico: se falhar aqui, o erro aparece com mais detalhe no Login.
            }
        }
    }
}
