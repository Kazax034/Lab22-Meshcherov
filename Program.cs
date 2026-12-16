
using System;
using System.Collections.Generic;

HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" };

// Добавление исключения
Console.Write("Введите слово для добавления в исключения: ");
string addWord = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (excludedWords.Add(addWord))
{
    Console.WriteLine("Исключение добавлено");
}
else
{
    Console.WriteLine("Такое исключение уже есть");
}

Console.Write("Введите слово для удаления из исключений: ");
string removeWord = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (excludedWords.Remove(removeWord))
{
    Console.WriteLine("Исключение удалено");
}
else
{
    Console.WriteLine("Такого исключения нет");
}

Console.WriteLine($"Количество исключений: {excludedWords.Count}");

Console.Write("Введите текст: ");
string text = Console.ReadLine() ?? "";

string[] words = text.ToLowerInvariant()
    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

Dictionary<string, int> frequencies = new Dictionary<string, int>();

foreach (string word in words)
{
    if (!excludedWords.Contains(word))
    {
        AddWord(frequencies, word);
    }
}

int totalWords = words.Length;
int countedWords = SumFrequencies(frequencies);
int skippedWords = totalWords - countedWords;

Console.WriteLine();
Console.WriteLine(">>> Анализ слов <<<");
Console.WriteLine();

Console.WriteLine($"Исходная строка: [{text}]");
Console.WriteLine($"Всего слов: {totalWords}");
Console.WriteLine($"Пропущено слов: {skippedWords}");
Console.WriteLine($"Учтено слов: {countedWords}");
Console.WriteLine($"Разных учтённых слов: {frequencies.Count}");

Console.WriteLine();
Console.WriteLine("Частоты слов:");

PrintFrequencies(frequencies);

Console.WriteLine();
Console.Write("Введите слово для поиска: ");
string searchWord = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (frequencies.TryGetValue(searchWord, out int count))
{
    Console.WriteLine($"Количество вхождений: {count}");
}
else
{
    Console.WriteLine("Слово не найдено");
}

Console.WriteLine();
Console.Write("Введите вторую строку для поиска общих слов: ");
string secondText = Console.ReadLine() ?? "";

HashSet<string> commonWords = FindCommonWords(text, secondText);

Console.WriteLine("Общие слова:");

if (commonWords.Count == 0)
{
    Console.WriteLine("Общих слов нет");
}
else
{
    foreach (string word in commonWords)
    {
        Console.WriteLine(word);
    }
}

void AddWord(Dictionary<string, int> frequencies, string word)
{
    if (frequencies.TryGetValue(word, out int count))
    {
        frequencies[word] = count + 1;
    }
    else
    {
        frequencies.Add(word, 1);
    }
}

void PrintFrequencies(Dictionary<string, int> frequencies)
{
    if (frequencies.Count == 0)
    {
        Console.WriteLine("Нет слов для анализа");
        return;
    }

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}

int SumFrequencies(Dictionary<string, int> frequencies)
{
    int sum = 0;

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        sum += entry.Value;
    }

    return sum;
}

HashSet<string> FindCommonWords(string firstText, string secondText)
{
    string[] firstWords = firstText.ToLowerInvariant()
        .Split(' ', StringSplitOptions.RemoveEmptyEntries);

    string[] secondWords = secondText.ToLowerInvariant()
        .Split(' ', StringSplitOptions.RemoveEmptyEntries);

    HashSet<string> firstSet = new HashSet<string>(firstWords);
    HashSet<string> secondSet = new HashSet<string>(secondWords);

    firstSet.IntersectWith(secondSet);

    return firstSet;
}
