using System;
using System.Security.Cryptography;

namespace Chapter.WebApi.Services
{
    /// <summary>
    /// Proteção de senhas com PBKDF2 (HMAC-SHA256, 100.000 iterações) e salt aleatório.
    /// Formato armazenado: Base64(salt[16] + hash[32]) = 64 caracteres (cabe em VARCHAR(120)).
    /// </summary>
    public static class SenhaHasher
    {
        private const int TamanhoSalt = 16;
        private const int TamanhoHash = 32;
        private const int Iteracoes = 100_000;

        public static string Gerar(string senha)
        {
            var salt = new byte[TamanhoSalt];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            var hash = Derivar(senha, salt);

            var resultado = new byte[TamanhoSalt + TamanhoHash];
            Buffer.BlockCopy(salt, 0, resultado, 0, TamanhoSalt);
            Buffer.BlockCopy(hash, 0, resultado, TamanhoSalt, TamanhoHash);

            return Convert.ToBase64String(resultado);
        }

        public static bool Verificar(string senha, string armazenado)
        {
            try
            {
                var bytes = Convert.FromBase64String(armazenado);
                if (bytes.Length != TamanhoSalt + TamanhoHash) return false;

                var salt = new byte[TamanhoSalt];
                var hashEsperado = new byte[TamanhoHash];
                Buffer.BlockCopy(bytes, 0, salt, 0, TamanhoSalt);
                Buffer.BlockCopy(bytes, TamanhoSalt, hashEsperado, 0, TamanhoHash);

                var hash = Derivar(senha, salt);
                return CryptographicOperations.FixedTimeEquals(hash, hashEsperado);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] Derivar(string senha, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(senha, salt, Iteracoes, HashAlgorithmName.SHA256))
                return pbkdf2.GetBytes(TamanhoHash);
        }
    }
}
