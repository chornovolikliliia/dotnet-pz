using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main()
    {
        // Історія обчислень спочатку порожня й наповнюється під час роботи програми
        List<string> history = new List<string>();
        bool isRunning = true;

        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (isRunning)
        {
            Console.WriteLine("\n=== КАЛЬКУЛЯТОР ВИРАЗІВ (ВАРІАНТ 2) ===");
            Console.WriteLine("1. Вихід");
            Console.WriteLine("2. Обчислити вираз (наприклад: 12 + 7)");
            Console.WriteLine("3. Показати історію обчислень за сеанс");

            int choice = ReadMenuChoice("Оберіть пункт меню (1–3): ", 1, 3);

            isRunning = choice switch
            {
                1 => HandleExit(),
                2 => HandleCalculateExpression(history),
                3 => HandleShowHistory(history),
                _ => true
            };
        }
    }

    // --- Методи обробки пунктів меню ---

    static bool HandleExit()
    {
        Console.WriteLine("Роботу завершено. До зустрічі!");
        return false;
    }

    static bool HandleCalculateExpression(List<string> history)
    {
        Console.Write("\nВведіть вираз (число оператор число, наприклад 12 + 7): ");
        string? rawInput = Console.ReadLine();

        if (!TryParseExpression(rawInput, out double left, out char op, out double right, out string errorMessage))
        {
            Console.WriteLine($"Помилка: {errorMessage}");
            return true;
        }

        if (!TryCalculate(left, op, right, out double result, out string calcError))
        {
            Console.WriteLine($"Помилка: {calcError}");
            return true;
        }

        string formattedRecord = $"{FormatNumber(left)} {op} {FormatNumber(right)} = {FormatNumber(result)}";
        Console.WriteLine($"Результат: {formattedRecord}");
        history.Add(formattedRecord);

        return true;
    }

    static bool HandleShowHistory(List<string> history)
    {
        Console.WriteLine("\n--- Історія обчислень за сеанс ---");
        if (history.Count == 0)
        {
            Console.WriteLine("Історія поки що порожня. Обчисліть хоча б один вираз.");
            return true;
        }

        for (int i = 0; i < history.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {history[i]}");
        }

        return true;
    }

    // --- Робочі методи розбору та обчислень ---

    static bool TryParseExpression(
        string? input,
        out double left,
        out char op,
        out double right,
        out string errorMessage)
    {
        left = 0;
        op = '\0';
        right = 0;
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            errorMessage = "Порожній рядок. Введіть вираз у форматі: число оператор число.";
            return false;
        }

        string trimmed = input.Trim();
        string[] parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        string leftStr;
        string opStr;
        string rightStr;

        if (parts.Length == 3)
        {
            leftStr = parts[0];
            opStr = parts[1];
            rightStr = parts[2];
        }
        else if (parts.Length == 1)
        {
            // Підтримка записів без пробілів навколо оператора, наприклад: 12+7 або -5*3
            if (!TrySplitCompactExpression(parts[0], out leftStr, out opStr, out rightStr, out errorMessage))
            {
                return false;
            }
        }
        else
        {
            errorMessage = "Невірний формат виразу. Очікується: число оператор число (наприклад, 12 + 7).";
            return false;
        }

        if (opStr.Length != 1)
        {
            errorMessage = $"Оператор \"{opStr}\" не підтримується. Використовуйте +, -, * або /.";
            return false;
        }

        op = opStr[0];
        if (op is not ('+' or '-' or '*' or '/'))
        {
            errorMessage = $"Операція '{op}' не підтримується. Доступні оператори: +, -, *, /.";
            return false;
        }

        if (!TryParseDoubleFlexible(leftStr, out left))
        {
            errorMessage = $"Некоректне ліве число: \"{leftStr}\".";
            return false;
        }

        if (!TryParseDoubleFlexible(rightStr, out right))
        {
            errorMessage = $"Некоректне праве число: \"{rightStr}\".";
            return false;
        }

        if (double.IsNaN(left) || double.IsInfinity(left) || double.IsNaN(right) || double.IsInfinity(right))
        {
            errorMessage = "Число виходить за допустимі межі для типу double.";
            return false;
        }

        return true;
    }

    static bool TrySplitCompactExpression(
        string compact,
        out string leftStr,
        out string opStr,
        out string rightStr,
        out string errorMessage)
    {
        leftStr = string.Empty;
        opStr = string.Empty;
        rightStr = string.Empty;
        errorMessage = string.Empty;

        char[] supportedOps = ['+', '-', '*', '/'];
        int startIndex = (compact.Length > 0 && (compact[0] == '+' || compact[0] == '-')) ? 1 : 0;
        int opIndex = compact.IndexOfAny(supportedOps, startIndex);

        if (opIndex <= 0 || opIndex >= compact.Length - 1)
        {
            errorMessage = "Невірний формат виразу. Введіть два числа та оператор (+, -, *, /).";
            return false;
        }

        leftStr = compact[..opIndex];
        opStr = compact[opIndex].ToString();
        rightStr = compact[(opIndex + 1)..];

        // Якщо одразу після оператора стоїть знак мінус (наприклад, 10/-2)
        if (rightStr.Length == 0 && opIndex + 1 < compact.Length)
        {
            errorMessage = "Відсутнє друге число після оператора.";
            return false;
        }

        return true;
    }

    static bool TryCalculate(double left, char op, double right, out double result, out string errorMessage)
    {
        result = 0;
        errorMessage = string.Empty;

        switch (op)
        {
            case '+':
                result = left + right;
                break;
            case '-':
                result = left - right;
                break;
            case '*':
                result = left * right;
                break;
            case '/':
                if (right == 0)
                {
                    errorMessage = "Ділення на нуль неможливе.";
                    return false;
                }
                result = left / right;
                break;
            default:
                errorMessage = $"Операція '{op}' не підтримується.";
                return false;
        }

        if (double.IsNaN(result) || double.IsInfinity(result))
        {
            errorMessage = "Результат обчислення виходить за межі допустимого діапазону.";
            return false;
        }

        return true;
    }

    static int ReadMenuChoice(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input?.Trim(), out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Некоректний вибір. Введіть ціле число від {min} до {max}.");
        }
    }

    static bool TryParseDoubleFlexible(string text, out double value)
    {
        string normalized = text.Trim().Replace(',', '.');
        return double.TryParse(
            normalized,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out value);
    }

    static string FormatNumber(double value)
    {
        if (Math.Abs(value) < 1e-12)
        {
            value = 0;
        }

        string formatted = value.ToString("0.##", CultureInfo.InvariantCulture);
        return formatted;
    }
}