using System;
using System.IO;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Введіть шлях до вихідного файлу: ");
        string sourcePath = NormalizePath(Console.ReadLine());

        Console.Write("Введіть шлях до файлу, в який потрібно скопіювати дані: ");
        string destPath = NormalizePath(Console.ReadLine());

        try
        {
            if (string.IsNullOrWhiteSpace(sourcePath) || string.IsNullOrWhiteSpace(destPath))
            {
                Console.WriteLine("Помилка: шлях не може бути порожнім.");
                return;
            }

            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("Файл не знайдено.", sourcePath);

            string? destDir = Path.GetDirectoryName(destPath);
            if (!string.IsNullOrWhiteSpace(destDir) && !Directory.Exists(destDir))
                Directory.CreateDirectory(destDir);

            using (StreamReader reader = new StreamReader(sourcePath, Encoding.UTF8))
            using (StreamWriter writer = new StreamWriter(destPath, false, Encoding.UTF8))
            {
                string content = reader.ReadToEnd();
                writer.Write(content);
            }

            Console.WriteLine("Файл успішно скопійовано!");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Помилка: вихідний файл не знайдено.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Помилка: немає прав доступу до файлу або папки.");
        }
        catch (IOException ex)
        {
            Console.WriteLine("Помилка вводу/виводу: " + ex.Message);
        }
    }

    private static string NormalizePath(string? input)
    {
        return (input ?? string.Empty).Trim().Trim('"');
    }
}