using System;

Console.Write("Введите число: ");
if (!int.TryParse(Console.ReadLine(), out int n))
{
    Console.WriteLine("Ошибка ввода");
    return;
}

Console.WriteLine(IsPrime(n) ? "Простое число" : "Не простое число");

static bool IsPrime(int number)
{
    if (number <= 1)
    {
        return false;
    }

    for (int i = 2; i <= Math.Sqrt(number); i++)
    {
        if (number % i == 0)
        {
            return false;
        }
    }

    return true;
}
