using System;

Console.Write("Введите баллы (0-100): ");
if (!int.TryParse(Console.ReadLine(), out int score))
{
    Console.WriteLine("Ошибка ввода");
    return;
}

if (score >= 91 && score <= 100)
{
    Console.WriteLine("Отлично (5)");
}
else if (score >= 71 && score <= 90)
{
    Console.WriteLine("Хорошо (4)");
}
else if (score >= 51 && score <= 70)
{
    Console.WriteLine("Удовлетворительно (3)");
}
else if (score >= 0 && score <= 50)
{
    Console.WriteLine("Неудовлетворительно (2)");
}
else
{
    Console.WriteLine("Ошибка: балл вне диапазона");
}
