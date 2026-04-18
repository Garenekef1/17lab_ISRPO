using System;

Console.Write("Введите целевой этаж (>=1): ");
if (!int.TryParse(Console.ReadLine(), out int targetFloor) || targetFloor < 1)
{
    Console.WriteLine("Ошибка ввода");
    return;
}

int currentFloor = 1;
while (currentFloor < targetFloor)
{
    currentFloor++;
    Console.WriteLine($"Поднимаемся... текущий этаж: {currentFloor}");
}

Console.WriteLine("Подъем завершен");
