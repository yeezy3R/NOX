using System;
using System.Security.Cryptography;

namespace StockFlow
{
    /// <summary>
    /// Guarda as palavras-passe "baralhadas" (hash PBKDF2 com sal), nunca em texto simples.
    /// As contas antigas (texto simples) continuam a funcionar e são convertidas no primeiro login.
    /// </summary>
    internal static class Senhas
    {
        private const string Prefixo = "PBKDF2$";
        private const int Iteracoes = 10000;

        public static string Gerar(string senha)
        {
            byte[] sal = new byte[16];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
                rng.GetBytes(sal);

            byte[] hash = Derivar(senha, sal);
            return Prefixo + Convert.ToBase64String(sal) + "$" + Convert.ToBase64String(hash);
        }

        public static bool EstaProtegida(string guardada)
        {
            return guardada != null && guardada.StartsWith(Prefixo, StringComparison.Ordinal);
        }

        public static bool Verificar(string senha, string guardada)
        {
            if (string.IsNullOrEmpty(guardada) || senha == null)
                return false;

            // Conta antiga, ainda em texto simples
            if (!EstaProtegida(guardada))
                return guardada == senha;

            string[] partes = guardada.Split('$');
            if (partes.Length != 3)
                return false;

            try
            {
                byte[] sal = Convert.FromBase64String(partes[1]);
                byte[] esperado = Convert.FromBase64String(partes[2]);
                byte[] atual = Derivar(senha, sal);

                if (atual.Length != esperado.Length)
                    return false;

                int diferenca = 0;
                for (int i = 0; i < atual.Length; i++)
                    diferenca |= atual[i] ^ esperado[i];

                return diferenca == 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] Derivar(string senha, byte[] sal)
        {
            using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(senha, sal, Iteracoes, HashAlgorithmName.SHA256))
                return kdf.GetBytes(32);
        }
    }
}
