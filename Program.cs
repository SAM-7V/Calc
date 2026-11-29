using System.Data;
using System.Text;

namespace StepOne
{
    internal class Program
    {


        static double Calc(double a, double b, string operation)
        {
            switch (operation)
            {
                case "+":
                    {
                        return (a + b);
                    }

                case "-":
                    {
                        return (a - b);
                    }

                case "*":
                    {
                        return (a * b);
                    }

                case "/":
                    {
                        if (b == 0)
                        {
                            throw new DivideByZeroException("Делить на нуль нельзя!");
                        }

                        return (a / b);
                    }

                default:
                    {
                        throw new ArgumentException($"Не удалось распознать операцию: {operation}.");
                    }
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Калбкулятор запущен. Введите выражение или 'history' " +
                "для просмотра истории вычислений, 'exit' - выход.");

            var history = new List<string>();

            while(true)
            {
                Console.Write("> ");

                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }
                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
                if (input.Equals("history", StringComparison.OrdinalIgnoreCase))
                {
                    var msg = new StringBuilder();

                    msg.AppendLine("=== История вычислений ===");

                    for (int i = 0; i < history.Count; i++)
                    {
                        msg.AppendLine($"{i + 1}: {history[i]}");
                    }

                    Console.WriteLine(msg.ToString());

                    continue;
                }

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 3)
                {
                    Console.WriteLine("Введите выражение типа: 'число операция число', например: '5 + 3'.");
                    continue;
                }

                if (!double.TryParse(parts[0], out double num1) ||
                    !double.TryParse(parts[^1], out double num2))
                {
                    Console.WriteLine("Ошибка. Не у далось распознать ввод.");
                    continue;
                }

                string op = parts[1];

                try
                {
                    double res = Calc(num1, num2, op);
                    Console.WriteLine($"Результат: {res}");
                    history.Add($"{input} = {res}");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }

            }
        }
    }
}
