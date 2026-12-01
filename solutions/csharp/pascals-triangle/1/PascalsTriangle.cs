using System;
using System.Collections.Generic;

public static class PascalsTriangle
{
    public static IEnumerable<IEnumerable<int>> Calculate(int rows)
    {
        if (rows < 0)
            throw new ArgumentOutOfRangeException(nameof(rows));

        var result = new List<int[]>(rows);

        for (int i = 0; i < rows; i++)
        {
            var row = new int[i + 1];
            row[0] = 1;
            row[i] = 1;

            for (int j = 1; j < i; j++)
                row[j] = result[i - 1][j - 1] + result[i - 1][j];

            result.Add(row);
        }

        return result;
    }
}