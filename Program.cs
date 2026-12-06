using System.Collections.Generic;
// try
// {
//     Console.Write("Введите целое число: ");
//     int number = int.Parse(Console.ReadLine() ?? "");
//     Console.WriteLine($"Число: {number}");
// }
// catch (FormatException)
// {
//     Console.WriteLine("Ошибка: введите целое число");
// }
// Console.WriteLine("Программа продолжает работу");



// try
// {
//     Console.Write("Введите целое число: ");
//     int number = int.Parse(Console.ReadLine() ?? "");
//     Console.WriteLine(number);
// }
// catch (FormatException)
// {
//     Console.WriteLine("Ошибка: введите целое число");
// }

// try
// {
//     Console.Write("Делимое: ");
//     int first = int.Parse(Console.ReadLine() ?? "");

//     Console.Write("Делитель: ");
//     int second = int.Parse(Console.ReadLine() ?? "");

//     int result = first / second;
//     Console.WriteLine($"Результат: {result}");
// }
// catch (FormatException)
// {
//     Console.WriteLine("Ошибка: введите целое число");
// }
// catch (OverflowException)
// {
//     Console.WriteLine("Ошибка: число или результат вне диапазона int");
// }
// catch (DivideByZeroException)
// {
//     Console.WriteLine("Ошибка: деление на ноль");
// }

// void AddScore(List<int> scores, int score)
// {
    
//         if (score < 0 || score > 100)
//         {

//             throw new ArgumentOutOfRangeException(
//                 nameof(score), "Результат должен быть от 0 до 100");
//         }
    
//     scores.Add(score);
// }
// List<int> testScores = new List<int>();

// try
// {
//     AddScore(testScores, 80);
//     AddScore(testScores, -5);
//     AddScore(testScores, 90);
// }
// catch (ArgumentOutOfRangeException)
// {
//     Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
// }

// Console.WriteLine($"Сохранено результатов: {testScores.Count}");

// List<int> testScores = new List<int>();
// try
// {
//     AddScore(testScores, 0);
// }
// catch (ArgumentOutOfRangeException)
// {
//     Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
// }
// try
// {
//     AddScore(testScores, 100);
// }
// catch (ArgumentOutOfRangeException)
// {
//     Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
// }
// try
// {
//     AddScore(testScores, -1);
// }
// catch (ArgumentOutOfRangeException)
// {
//     Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
// }
// try
// {
//     AddScore(testScores, 101);
// }
// catch (ArgumentOutOfRangeException)
// {
//     Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
// }
// Console.WriteLine($"Сохранено результатов: {testScores.Count}");

// void AddScore(List<int> scores, int score)
// {
//     if (score < 0 || score > 100)
//     {
//         throw new ArgumentOutOfRangeException(nameof(score));
//     }

//     scores.Add(score);
// }
// try
// {
//     Console.Write("Введите целое число: ");
//     int number = int.Parse(Console.ReadLine() ?? "");
//     Console.WriteLine($"Число: {number}");
// }
// catch (FormatException)
// {
//     Console.WriteLine("Ошибка: введите целое число");
// }
// catch (OverflowException)
// {
//     Console.WriteLine("Ошибка: число вне диапазона int");
// }
// finally
// {
//     Console.WriteLine("Попытка ввода завершена");
// }

// Console.Write("Введите целое число: ");
// string input = Console.ReadLine() ?? "";

// if (int.TryParse(input, out int number))
// {
//     Console.WriteLine($"Число: {number}");
// }
// else
// {
//     Console.WriteLine("Не удалось прочитать целое число");
// }

// int ReadCount()
// {
//     while (true)
//     {
//         Console.Write("Сколько результатов сохранить (0–10): ");
//         string input = Console.ReadLine() ?? "";

//         if (int.TryParse(input, out int count) && count >= 0 && count <= 10)
//         {
//             return count;
//         }

//         Console.WriteLine("Введите целое число от 0 до 10");
//     }
// }
// Console.WriteLine(ReadCount());

// string input = "0";
// if (int.TryParse(input, out int number))
// {
//     Console.WriteLine($"Принято число: {number}");
// }else
// {
//     Console.WriteLine("Не удалось прочитать целое число");
// }

int count = ReadIntInRange("Сколько результатов сохранить (0–10): ", 0, 10);
List<int> scores = new List<int>();
int errors = 0;
while (scores.Count < count)
{
    try
    {
        Console.Write($"Результат {scores.Count + 1}: ");
        int score = int.Parse(Console.ReadLine() ?? "");
        AddScore(scores, score);
        Console.WriteLine("Результат сохранён");
    }
    catch (FormatException)
    {
        errors++;
        Console.WriteLine("Ошибка: введите целое число");
    }
    catch (OverflowException)
    {
        errors++;
        Console.WriteLine("Ошибка: число вне диапазона int");
    }
    catch (ArgumentOutOfRangeException)
    {
        errors++;
        Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
    }
    finally
    {
        Console.WriteLine("Попытка ввода завершена");
    }
}

int sum = SumScores(scores);
Console.WriteLine(">>> Итоги ввода <<<");
Console.WriteLine($"Сохранено результатов: {scores.Count}");
Console.WriteLine($"Ошибок ввода результатов: {errors}");
Console.WriteLine("Результаты:");
if (scores.Count == 0)
{
    Console.WriteLine("Список пуст");
    Console.WriteLine($"Сумма: {sum}");
    Console.WriteLine("Среднее не вычисляется: список пуст");
} else
{
    for (int i = 0; i < scores.Count; i++)
    {
        Console.WriteLine($"{i}: {scores[i]}");
    }

    double average = (double)sum / scores.Count;
    Console.WriteLine($"Сумма: {sum}");
    Console.WriteLine($"Среднее: {average}");
}
void AddScore(List<int> scores, int score)
{
    if (score < 0 || score > 100)
    {
        throw new ArgumentOutOfRangeException(nameof(score), "Результат должен быть от 0 до 100");
    }
    scores.Add(score);
}
int ReadCount()
{
    while (true)
    {
        Console.Write("Сколько результатов сохранить (0–10): ");
        string input = Console.ReadLine() ?? "";
        if (int.TryParse(input, out int count) && count >= 0 && count <= 10)
        {
            return count;
        }
    Console.WriteLine("Введите целое число от 0 до 10");
    }
}
int SumScores(List<int> scores)
{
    int total = 0;
    for (int i = 0; i < scores.Count; i++)
    {
        total += scores[i];
    }
    return total;
}
int ReadIntInRange(string prompt, int min, int max)
{
    if (min > max)
    {
        throw new ArgumentException("минимальное значение не может быть больше максимального");
    }
    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? "";
        if (int.TryParse(input, out int value) && value >= min && value <= max)
        {
            return value;
        }
        Console.WriteLine($"Введите целое число от {min} до {max}");
    }
}