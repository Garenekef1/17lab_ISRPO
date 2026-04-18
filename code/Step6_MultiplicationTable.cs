using System;

Console.Write("Введите число: ");
if (!int.TryParse(Console.ReadLine(), out int number))
{
    Console.WriteLine("Ошибка ввода");
    return;
}

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{number} x {i} = {number * i}");
}
