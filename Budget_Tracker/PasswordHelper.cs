
using System;
using System.Security.Cryptography;

namespace Budget_Tracker
{
    public static class PasswordHelper
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;

        // Generate a salted password hash
        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        // Verify an entered password
        public static bool VerifyPassword(
            string enteredPassword,
            string storedPassword)
        {
            try
            {
                string[] parts = storedPassword.Split('$');

                if (parts.Length != 4 || parts[0] != "PBKDF2")
                    return false;

                int iterations = int.Parse(parts[1]);

                if (iterations < 1 || iterations > 1000000)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] storedHash = Convert.FromBase64String(parts[3]);

                if (salt.Length != SaltSize ||
                    storedHash.Length != HashSize)
                    return false;

                byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                    enteredPassword,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    HashSize
                );

                return CryptographicOperations.FixedTimeEquals(
                    enteredHash,
                    storedHash
                );
            }
            catch
            {
                return false;
            }
        }
    }
}
