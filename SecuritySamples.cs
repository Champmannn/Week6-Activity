using System.Security.Cryptography;
using System.Text;

namespace HelpdeskPatchDemo;

/// <summary>PBKDF2 helper for wiring into a real parameterized users-table repository.</summary>
public static class PasswordHashing
{
    public const int Iterations = 600_000;
    public const int SaltSize = 16;
    public const int HashSize = 32;

    public static (byte[] Salt, byte[] Hash) Create(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        return (salt, Derive(password, salt));
    }

    public static bool Verify(string password, byte[] salt, byte[] expectedHash) =>
        CryptographicOperations.FixedTimeEquals(Derive(password, salt), expectedHash);

    private static byte[] Derive(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
}

/// <summary>Small CSV export helper for a report; save under a user-selected path.</summary>
public static class CsvReport
{
    public static string Escape(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
    public static void Write(string path, IEnumerable<(string Name, string Value)> rows)
    {
        var lines = new List<string> { "Name,Value" };
        lines.AddRange(rows.Select(row => $"{Escape(row.Name)},{Escape(row.Value)}"));
        File.WriteAllLines(path, lines, new UTF8Encoding(true));
    }
}

public static class AppLog
{
    public static void Write(string level, string message)
    {
        var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Week6HelpdeskDemo");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "app.log");
        var safeMessage = message.Replace('\r', ' ').Replace('\n', ' ');
        File.AppendAllText(path, $"{DateTimeOffset.Now:O}\t{level}\t{typeof(AppLog).Assembly.GetName().Version}\t{safeMessage}{Environment.NewLine}");
    }
}
