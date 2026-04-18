using System;

Console.Write("Введите вес (кг): ");
if (!double.TryParse(Console.ReadLine(), out double weight) || weight <= 0)
{
    Console.WriteLine("Ошибка ввода веса");
    return;
}

Console.Write("Введите рост (м): ");
if (!double.TryParse(Console.ReadLine(), out double height) || height <= 0)
{
    Console.WriteLine("Ошибка ввода роста");
    return;
}

double bmi = weight / (height * height);
string category;
string recommendation;

if (bmi < 18.5)
{
    category = "Недостаточный вес";
    recommendation = "Рекомендуется консультация по набору массы и сбалансированное питание.";
}
else if (bmi < 25)
{
    category = "Нормальный вес";
    recommendation = "Поддерживайте текущий режим питания и физической активности.";
}
else if (bmi < 30)
{
    category = "Избыточный вес";
    recommendation = "Рекомендуется увеличить физическую активность и скорректировать рацион.";
}
else
{
    category = "Ожирение";
    recommendation = "Рекомендуется обратиться к врачу и составить план снижения веса.";
}

Console.WriteLine($"ИМТ: {bmi:F2}");
Console.WriteLine($"Категория: {category}");
Console.WriteLine($"Рекомендация: {recommendation}");
