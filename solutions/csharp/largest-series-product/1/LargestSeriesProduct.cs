using System;

public static class LargestSeriesProduct
{
    public static long GetLargestProduct(string digits, int span)
    {
        if (span < 0)
            throw new ArgumentException("Проміжок не може бути відʼємним.", nameof(span));

        if (span > digits.Length)
            throw new ArgumentException("Проміжок більший за довжину рядка.", nameof(span));

        foreach (char ch in digits)
        {
            if (ch < '0' || ch > '9')
                throw new ArgumentException("Рядок має містити лише цифри.", nameof(digits));
        }

        // порожній добуток дорівнює 1 (span = 0)
        long largest = 0;

        for (int start = 0; start + span <= digits.Length; start++)
        {
            long product = 1;

            for (int i = start; i < start + span; i++)
                product *= digits[i] - '0';

            if (product > largest)
                largest = product;
        }

        return span == 0 ? 1 : largest;
    }
}