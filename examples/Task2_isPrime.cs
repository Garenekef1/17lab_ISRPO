using System;

Console.Write("Введите число: ");
if (!int.TryParse(Console.ReadLine(), out int number))
{
    Console.WriteLine("Ошибка ввода");
    return;
}

bool result = IsPrime(number);
Console.WriteLine(result ? "Число простое" : "Число не простое");

static bool IsPrime(int number)
{
    if (number <= 1)
    {
        return false;
    }

    for (int i = 2; i * i <= number; i++)
    {
        if (number % i == 0)
        {
            return false;
        }
    }

    return true;
}
