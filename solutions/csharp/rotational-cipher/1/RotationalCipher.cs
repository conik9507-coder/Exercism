using System;
using System.Text;

public static class RotationalCipher
{
    public static string Rotate(string text, int shiftKey)
    {
        int key = ((shiftKey % 26) + 26) % 26; // ключі 0 і 26 дають однаковий результат

        var result = new StringBuilder(text.Length);

        foreach (char ch in text)
        {
            if (ch >= 'a' && ch <= 'z')
                result.Append((char)('a' + (ch - 'a' + key) % 26));
            else if (ch >= 'A' && ch <= 'Z')
                result.Append((char)('A' + (ch - 'A' + key) % 26));
            else
                result.Append(ch); // пробіли, цифри, розділові знаки не змінюємо
        }

        return result.ToString();
    }
}