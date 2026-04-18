using System;

Console.Write("Введите сумму счета: ");
if (!double.TryParse(Console.ReadLine(), out double bill) || bill < 0)
{
    Console.WriteLine("Ошибка ввода суммы");
    return;
}

Console.Write("Введите процент чаевых: ");
if (!double.TryParse(Console.ReadLine(), out double percent) || percent < 0)
{
    Console.WriteLine("Ошибка ввода процента");
    return;
}

double tips = bill * (percent / 100.0);
double total = bill + tips;

Console.WriteLine($"Чаевые: {tips:F2}");
Console.WriteLine($"Итого: {total:F2}");
