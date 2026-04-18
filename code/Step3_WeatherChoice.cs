using System;

Console.Write("Введите температуру: ");
if (!double.TryParse(Console.ReadLine(), out double temperature))
{
    Console.WriteLine("Ошибка ввода");
    return;
}

if (temperature >= 20)
{
    Console.WriteLine("Надеть легкую одежду");
}
else
{
    Console.WriteLine("Надеть теплую одежду");
}
