using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        // 1. Запрашиваем путь к папке с проверкой существования
        string targetDirectory;
        while (true)
        {
            Console.Write("Введите путь к папке: ");
            string? inputPath = Console.ReadLine()?.Trim().Trim('"');

            if (!string.IsNullOrWhiteSpace(inputPath) && Directory.Exists(inputPath))
            {
                targetDirectory = inputPath;
                break;
            }

            Console.WriteLine("Ошибка: папка не найдена. Попробуйте снова.\n");
        }

        // 2. Запрашиваем расширение файла
        string targetExtension;
        while (true)
        {
            Console.Write("Введите расширение файлов (например, cs или .cs): ");
            string? inputExt = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(inputExt))
            {
                // Если пользователь ввёл "cs" без точки, добавляем точку автоматически
                targetExtension = inputExt.StartsWith('.') ? inputExt : "." + inputExt;
                break;
            }

            Console.WriteLine("Ошибка: расширение не может быть пустым. Попробуйте снова.\n");
        }

        Console.WriteLine("\nИдёт подсчёт...");

        // Получаем все файлы с точным совпадением расширения
        var files = Directory.EnumerateFiles(targetDirectory, "*.*", SearchOption.AllDirectories)
            .Where(file => Path.GetExtension(file).Equals(targetExtension, StringComparison.OrdinalIgnoreCase))
            .ToList();

        long totalChars = 0;
        long totalCharsNoSpaces = 0;
        long totalWords = 0;
        int processedFiles = 0;

        Parallel.ForEach(files, file =>
        {
            try
            {
                string content = File.ReadAllText(file);

                long chars = content.Length;
                long charsNoSpaces = content.Count(c => !char.IsWhiteSpace(c));
                long words = CountWords(content);

                Interlocked.Add(ref totalChars, chars);
                Interlocked.Add(ref totalCharsNoSpaces, charsNoSpaces);
                Interlocked.Add(ref totalWords, words);
                Interlocked.Increment(ref processedFiles);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении {Path.GetFileName(file)}: {ex.Message}");
            }
        });

        Console.WriteLine("\n--- Результаты ---");
        Console.WriteLine($"Папка: {targetDirectory}");
        Console.WriteLine($"Расширение: {targetExtension}");
        Console.WriteLine($"Обработано файлов: {processedFiles}");
        Console.WriteLine($"Всего символов (с пробелами): {totalChars:N0}");
        Console.WriteLine($"Всего символов (без пробелов): {totalCharsNoSpaces:N0}");
        Console.WriteLine($"Всего слов: {totalWords:N0}");
        Console.WriteLine($"Всего страниц: {totalWords/250:N0}");

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    static long CountWords(string text)
    {
        long count = 0;
        bool inWord = false;

        foreach (char c in text)
        {
            if (char.IsWhiteSpace(c))
            {
                inWord = false;
            }
            else if (!inWord)
            {
                inWord = true;
                count++;
            }
        }

        return count;
    }
}
