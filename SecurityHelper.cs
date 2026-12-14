using System;
using System.IO;
using System.Security.Cryptography;

namespace Week4_CRUD
{
    public static class SecurityHelper
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;

        public static readonly string AppDataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PersonalLibrarySystem");

        public static readonly string LogFilePath = Path.Combine(AppDataFolder, "app.log");
        public static readonly string SettingsFilePath = Path.Combine(AppDataFolder, "settings.txt");

        static SecurityHelper()
        {
            Directory.CreateDirectory(AppDataFolder);
        }

        // PBKDF2-SHA256 Password Hashing
        public static (byte[] Salt, byte[] Hash) HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return (salt, hash);
        }

        // Constant-time Password Verification
        public static bool VerifyPassword(string password, byte[] salt, byte[] storedHash)
        {
            byte[] computedHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
        }

        // Structured AppData Logging (Never log passwords!)
        public static void Log(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(AppDataFolder);
                string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}";
                File.AppendAllText(LogFilePath, entry + Environment.NewLine);
            }
            catch
            {
                // Prevent logging failures from crashing the UI
            }
        }

        // AppData User Preference Persistence
        public static void SaveLastFilter(string filterText)
        {
            Directory.CreateDirectory(AppDataFolder);
            File.WriteAllText(SettingsFilePath, filterText ?? string.Empty);
        }

        public static string LoadLastFilter()
        {
            if (File.Exists(SettingsFilePath))
            {
                return File.ReadAllText(SettingsFilePath);
            }
            return string.Empty;
        }
    }
}