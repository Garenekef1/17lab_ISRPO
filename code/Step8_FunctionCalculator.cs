using System;

Console.Write("Введите первое число: ");
if (!double.TryParse(Console.ReadLine(), out double a))
{
    Console.WriteLine("Ошибка ввода");
    return;
}

Console.Write("Введите второе число: ");
if (!double.TryParse(Console.ReadLine(), out double b))
{
    Console.WriteLine("Ошибка ввода");
    return;
}

Console.WriteLine($"Сложение: {Sum(a, b)}");
Console.WriteLine($"Вычитание: {Subtract(a, b)}");
Console.WriteLine($"Умножение: {Multiply(a, b)}");

if (b == 0)
{
    Console.WriteLine("Деление: деление на ноль");
}
else
{
    Console.WriteLine($"Деление: {Divide(a, b)}");
}

static double Sum(double x, double y) => x + y;
static double Subtract(double x, double y) => x - y;
static double Multiply(double x, double y) => x * y;
static double Divide(double x, double y) => x / y;
