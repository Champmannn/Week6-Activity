using System.Globalization;
using System.Text;

namespace HelpdeskPatchDemo;

public sealed record Ticket(string User, string Title, string Status);

/// <summary>Small RFC 4180-style CSV reader/writer for the three ticket columns.</summary>
public static class CsvTicketStore
{
    public static string Encode(Ticket ticket) => string.Join(',',
        Quote(ticket.User), Quote(ticket.Title), Quote(ticket.Status));

    public static Ticket Decode(string line)
    {
        var fields = ParseRecord(line);
        if (fields.Count != 3)
            throw new FormatException($"Expected 3 CSV columns; found {fields.Count}.");
        return new Ticket(fields[0], fields[1], fields[2]);
    }

    public static IReadOnlyList<Ticket> ReadAll(string path)
    {
        if (!File.Exists(path)) return Array.Empty<Ticket>();
        var result = new List<Ticket>();
        foreach (var line in File.ReadLines(path))
            if (line.Length != 0) result.Add(Decode(line));
        return result;
    }

    public static void Append(string path, Ticket ticket)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        File.AppendAllText(path, Encode(ticket) + Environment.NewLine, new UTF8Encoding(false));
    }

    private static string Quote(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

    // A single-record parser: quoted commas and doubled quote marks are preserved.
    private static List<string> ParseRecord(string line)
    {
        var fields = new List<string>();
        var field = new StringBuilder();
        var quoted = false;
        var afterQuote = false;
        for (var i = 0; i < line.Length; i++)
        {
            var ch = line[i];
            if (quoted)
            {
                if (ch == '"' && i + 1 < line.Length && line[i + 1] == '"')
                { field.Append('"'); i++; }
                else if (ch == '"') { quoted = false; afterQuote = true; }
                else field.Append(ch);
                continue;
            }
            if (ch == ',' ) { fields.Add(field.ToString()); field.Clear(); afterQuote = false; }
            else if (ch == '"' && field.Length == 0 && !afterQuote) quoted = true;
            else if (afterQuote && ch == ' ') continue;
            else { field.Append(ch); afterQuote = false; }
        }
        if (quoted) throw new FormatException("CSV record has an unclosed quoted field.");
        fields.Add(field.ToString());
        return fields;
    }
}
