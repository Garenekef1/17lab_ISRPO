using System;

var random = new Random();
bool playAgain = true;

while (playAgain)
{
    int secret = random.Next(1, 101);
    int attempts = 0;
    bool guessed = false;

    Console.WriteLine("Я загадал число от 1 до 100.");

    while (!guessed)
    {
        Console.Write("Введите вашу попытку: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int guess))
        {
            Console.WriteLine("Некорректный ввод");
            continue;
        }

        if (guess < 1 || guess > 100)
        {
            Console.WriteLine("Число должно быть от 1 до 100");
            continue;
        }

        attempts++;

        if (guess < secret)
        {
            Console.WriteLine("Больше");
        }
        else if (guess > secret)
        {
            Console.WriteLine("Меньше");
        }
        else
        {
            guessed = true;
            Console.WriteLine($"Угадано за {attempts} попыток");
        }
    }

    Console.Write("Сыграть снова? (да/нет): ");
    string? answer = Console.ReadLine();
    playAgain = answer != null && answer.Trim().ToLower() == "да";
}
