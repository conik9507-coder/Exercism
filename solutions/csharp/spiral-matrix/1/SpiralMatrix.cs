using System;

public class SpiralMatrix
{
    public static int[,] GetMatrix(int size)
    {
        if (size < 0)
            throw new ArgumentOutOfRangeException(nameof(size));

        var matrix = new int[size, size];

        int top = 0, bottom = size - 1;
        int left = 0, right = size - 1;
        int value = 1;

        while (top <= bottom && left <= right)
        {
            // верхній рядок: зліва направо
            for (int col = left; col <= right; col++)
                matrix[top, col] = value++;
            top++;

            // правий стовпець: зверху вниз
            for (int row = top; row <= bottom; row++)
                matrix[row, right] = value++;
            right--;

            // нижній рядок: справа наліво
            if (top <= bottom)
            {
                for (int col = right; col >= left; col--)
                    matrix[bottom, col] = value++;
                bottom--;
            }

            // лівий стовпець: знизу вгору
            if (left <= right)
            {
                for (int row = bottom; row >= top; row--)
                    matrix[row, left] = value++;
                left++;
            }
        }

        return matrix;
    }
}