using System;
using System.Linq;

public class Matrix
{
    private readonly int[][] _rows;

    public Matrix(string input)
    {
        _rows = input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray())
            .ToArray();
    }

    public int[] Row(int row)
    {
        return _rows[row - 1];
    }

    public int[] Column(int col)
    {
        return _rows.Select(r => r[col - 1]).ToArray();
    }
}