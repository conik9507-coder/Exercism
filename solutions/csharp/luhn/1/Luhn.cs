using System;

public static class Luhn
{
    public static bool IsValid(string number)
    {
        int sum = 0;
        int digitCount = 0;

        // йдемо справа наліво, щоб "друга цифра справа" визначалася лічильником
        for (int i = number.Length - 1; i >= 0; i--)
        {
            char ch = number[i];

            if (ch == ' ')
                continue;

            if (ch < '0' || ch > '9')
                return false; // будь-який інший символ робить число недійсним

            int digit = ch - '0';

            // кожна друга цифра справа (2-га, 4-та, ...) подвоюється
            if (digitCount % 2 == 1)
            {
                digit *= 2;
                if (digit > 9)
                    digit -= 9;
            }

            sum += digit;
            digitCount++;
        }

        // рядки з однією цифрою або менше недійсні
        return digitCount > 1 && sum % 10 == 0;
    }
}