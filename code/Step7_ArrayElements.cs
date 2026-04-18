using System;

int[] grades = { 5, 4, 5, 3, 4 };

Console.WriteLine("Элементы массива:");
for (int i = 0; i < grades.Length; i++)
{
    Console.WriteLine($"Индекс {i}: {grades[i]}");
}
