namespace Lab1
{
    public class InputHelper
    {
        private const int MinIntValue = -1_000_000;
        private const int MaxIntValue = 1_000_000;
        private const double MinDoubleValue = -1_000_000.0;
        private const double MaxDoubleValue = 1_000_000.0;
        private const long MinLongValue = -1_000_000_000_000L;
        private const long MaxLongValue = 1_000_000_000_000L;
        private const int MinArrayLength = 1;
        private const int MaxArrayLength = 100;
        private const int MinArrayElement = -10_000;
        private const int MaxArrayElement = 10_000;

        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                int value;
                if (int.TryParse(s, out value))
                {
                    if (value >= MinIntValue && value <= MaxIntValue)
                    {
                        return value;
                    }
                    Console.WriteLine($"  ! Ошибка: число {value} вне диапазона [{MinIntValue}; {MaxIntValue}].");
                }
                else
                {
                    Console.WriteLine($"  ! Ошибка: \"{s}\" — не целое число.");
                }
            }
        }

        public static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                int value;
                if (int.TryParse(s, out value))
                {
                    if (value >= min && value <= max)
                    {
                        return value;
                    }
                    Console.WriteLine($"  ! Ошибка: число {value} вне диапазона [{min}; {max}].");
                }
                else
                {
                    Console.WriteLine($"  ! Ошибка: \"{s}\" — не целое число от {min} до {max}.");
                }
            }
        }

        public static long ReadLong(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                long value;
                if (long.TryParse(s, out value))
                {
                    if (value >= MinLongValue && value <= MaxLongValue)
                    {
                        return value;
                    }
                    Console.WriteLine($"  ! Ошибка: число {value} вне диапазона.");
                }
                else
                {
                    Console.WriteLine($"  ! Ошибка: \"{s}\" — не целое число.");
                }
            }
        }

        public static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                double value;
                if (double.TryParse(s, out value))
                {
                    if (value >= MinDoubleValue && value <= MaxDoubleValue)
                    {
                        return value;
                    }
                    Console.WriteLine($"  ! Ошибка: число {value} вне диапазона.");
                }
                else
                {
                    Console.WriteLine($"  ! Ошибка: \"{s}\" — не вещественное число (пример: 5,25 или 5.25).");
                }
            }
        }

        public static char ReadDigitChar(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                if (s != null && s.Length == 1 && s[0] >= '0' && s[0] <= '9')
                {
                    return s[0];
                }
                Console.WriteLine("  ! Ошибка: нужен ровно один символ-цифра '0'..'9'.");
            }
        }

        public static int[] ReadIntArray(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} (через пробел, длина {MinArrayLength}..{MaxArrayLength}): ");
                string s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s))
                {
                    Console.WriteLine("  ! Ошибка: пустой ввод.");
                    continue;
                }

                string[] parts = s.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < MinArrayLength || parts.Length > MaxArrayLength)
                {
                    Console.WriteLine($"  ! Ошибка: длина массива {parts.Length}, нужна {MinArrayLength}..{MaxArrayLength}.");
                    continue;
                }

                int[] arr = new int[parts.Length];
                bool ok = true;
                for (int i = 0; i < parts.Length; i++)
                {
                    int value;
                    if (!int.TryParse(parts[i], out value))
                    {
                        Console.WriteLine($"  ! Ошибка: элемент #{i + 1} (\"{parts[i]}\") — не целое число.");
                        ok = false;
                        break;
                    }
                    if (value < MinArrayElement || value > MaxArrayElement)
                    {
                        Console.WriteLine($"  ! Ошибка: элемент #{i + 1} = {value} вне диапазона [{MinArrayElement}; {MaxArrayElement}].");
                        ok = false;
                        break;
                    }
                    arr[i] = value;
                }

                if (ok)
                {
                    return arr;
                }
            }
        }
    }
}