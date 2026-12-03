namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        int result;
        while (!int.TryParse(Console.ReadLine(), out result))
        {
            ViewUtils.PrintError("Введите корректное целое число.");
            Console.Write(prompt);
        }
        return result;
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? null : input.Trim();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
    {
        Console.Write(prompt);
        var input = Console.ReadLine()?.Trim().ToLowerInvariant();
        return input is "y" or "yes" or "да" or "д";
    }
}