using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class CryptoSquare
{
    public static string NormalizedPlaintext(string plaintext)
    {
        return new string(plaintext
            .Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant)
            .ToArray());
    }

    public static IEnumerable<string> PlaintextSegments(string plaintext)
    {
        string normalized = NormalizedPlaintext(plaintext);

        if (normalized.Length == 0)
            return Enumerable.Empty<string>();

        int columns = (int)Math.Ceiling(Math.Sqrt(normalized.Length));
        var segments = new List<string>();

        for (int i = 0; i < normalized.Length; i += columns)
            segments.Add(normalized.Substring(i, Math.Min(columns, normalized.Length - i)));

        return segments;
    }

    public static string Encoded(string plaintext)
    {
        string normalized = NormalizedPlaintext(plaintext);

        if (normalized.Length == 0)
            return string.Empty;

        int columns = (int)Math.Ceiling(Math.Sqrt(normalized.Length));
        var result = new StringBuilder(normalized.Length);

        for (int col = 0; col < columns; col++)
            for (int i = col; i < normalized.Length; i += columns)
                result.Append(normalized[i]);

        return result.ToString();
    }

    public static string Ciphertext(string plaintext)
    {
        string normalized = NormalizedPlaintext(plaintext);

        if (normalized.Length == 0)
            return string.Empty;

        int columns = (int)Math.Ceiling(Math.Sqrt(normalized.Length));
        int rows = (int)Math.Ceiling((double)normalized.Length / columns);

        var chunks = new List<string>();

        for (int col = 0; col < columns; col++)
        {
            var chunk = new StringBuilder(rows);

            for (int row = 0; row < rows; row++)
            {
                int index = row * columns + col;
                chunk.Append(index < normalized.Length ? normalized[index] : ' ');
            }

            chunks.Add(chunk.ToString());
        }

        return string.Join(" ", chunks);
    }
}
