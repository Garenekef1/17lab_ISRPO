using System;

int[] values = { 12, 45, 7, 89, 34, 56 };
int max = values[0];

for (int i = 1; i < values.Length; i++)
{
    if (values[i] > max)
    {
        max = values[i];
    }
}

Console.WriteLine($"Максимальный элемент: {max}");
