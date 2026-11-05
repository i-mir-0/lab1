namespace Lab1
{
    public class Program
    {
        public static void Main()
        {
            Solutions solutions = new Solutions();
            Program program = new Program();

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("===== ЛАБОРАТОРНАЯ РАБОТА №1 =====");
                Console.WriteLine("1 - Задание 1 (Методы)");
                Console.WriteLine("2 - Задание 2 (Условия)");
                Console.WriteLine("3 - Задание 3 (Циклы)");
                Console.WriteLine("4 - Задание 4 (Массивы)");
                Console.WriteLine("0 - Выход");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": program.RunTask1(solutions); break;
                    case "2": program.RunTask2(solutions); break;
                    case "3": program.RunTask3(solutions); break;
                    case "4": program.RunTask4(solutions); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        // ЗАДАНИЕ 1. МЕТОДЫ 
        private void RunTask1(Solutions s)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                Console.WriteLine("--- Задание 1. Методы ---");
                Console.WriteLine("1 - Задача 1. Дробная часть");
                Console.WriteLine("3 - Задача 3. Букву в число");
                Console.WriteLine("5 - Задача 5. Двузначное");
                Console.WriteLine("7 - Задача 7. Диапазон");
                Console.WriteLine("9 - Задача 9. Равенство");
                Console.WriteLine("0 - Все задачи подряд");
                Console.WriteLine("b - Назад");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": Task1_1(s); break;
                    case "3": Task1_3(s); break;
                    case "5": Task1_5(s); break;
                    case "7": Task1_7(s); break;
                    case "9": Task1_9(s); break;
                    case "0":
                        Task1_1(s); Task1_3(s); Task1_5(s); Task1_7(s); Task1_9(s);
                        break;
                    case "b": back = true; break;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        private void Task1_1(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 1. Дробная часть.");
            Console.WriteLine("Вернуть только дробную часть числа x.");
            double d = InputHelper.ReadDouble("Введите вещественное число x: ");
            Console.WriteLine($"fraction({d}) = {s.Fraction(d):0.##########}");
        }

        private void Task1_3(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 3. Букву в число.");
            Console.WriteLine("Преобразовать символ-цифру в число.");
            char ch = InputHelper.ReadDigitChar("Введите цифру от '0' до '9': ");
            Console.WriteLine($"charToNum('{ch}') = {s.CharToNum(ch)}");
        }

        private void Task1_5(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 5. Двузначное.");
            Console.WriteLine("Проверить, что число x двузначное.");
            int n = InputHelper.ReadInt("Введите целое число x: ");
            Console.WriteLine($"is2Digits({n}) = {s.Is2Digits(n)}");
        }

        private void Task1_7(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 7. Диапазон.");
            Console.WriteLine("Проверить, что num входит в диапазон [min(a,b); max(a,b)].");
            int a = InputHelper.ReadInt("Введите целое число a: ");
            int b = InputHelper.ReadInt("Введите целое число b: ");
            int num = InputHelper.ReadInt("Введите целое число num: ");
            Console.WriteLine($"isInRange({a}, {b}, {num}) = {s.IsInRange(a, b, num)}");
        }

        private void Task1_9(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 9. Равенство.");
            Console.WriteLine("Проверить, что все три числа равны.");
            int a = InputHelper.ReadInt("Введите целое число a: ");
            int b = InputHelper.ReadInt("Введите целое число b: ");
            int c = InputHelper.ReadInt("Введите целое число c: ");
            Console.WriteLine($"isEqual({a}, {b}, {c}) = {s.IsEqual(a, b, c)}");
        }

        // ЗАДАНИЕ 2. УСЛОВИЯ
        private void RunTask2(Solutions s)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                Console.WriteLine("--- Задание 2. Условия ---");
                Console.WriteLine("1 - Задача 1. Модуль числа");
                Console.WriteLine("3 - Задача 3. Тридцать пять");
                Console.WriteLine("5 - Задача 5. Тройной максимум");
                Console.WriteLine("7 - Задача 7. Двойная сумма");
                Console.WriteLine("9 - Задача 9. День недели");
                Console.WriteLine("0 - Все задачи подряд");
                Console.WriteLine("b - Назад");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": Task2_1(s); break;
                    case "3": Task2_3(s); break;
                    case "5": Task2_5(s); break;
                    case "7": Task2_7(s); break;
                    case "9": Task2_9(s); break;
                    case "0":
                        Task2_1(s); Task2_3(s); Task2_5(s); Task2_7(s); Task2_9(s);
                        break;
                    case "b": back = true; break;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        private void Task2_1(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 1. Модуль числа.");
            Console.WriteLine("Вернуть модуль числа x.");
            int x = InputHelper.ReadInt("Введите целое число x: ");
            Console.WriteLine($"abs({x}) = {s.Abs(x)}");
        }

        private void Task2_3(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 3. Тридцать пять.");
            Console.WriteLine("true, если x делится на 3 или на 5, но не на оба сразу.");
            int x = InputHelper.ReadInt("Введите целое число x: ");
            Console.WriteLine($"is35({x}) = {s.Is35(x)}");
        }

        private void Task2_5(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 5. Тройной максимум.");
            Console.WriteLine("Вернуть максимальное из трёх чисел.");
            int x = InputHelper.ReadInt("Введите целое число x: ");
            int y = InputHelper.ReadInt("Введите целое число y: ");
            int z = InputHelper.ReadInt("Введите целое число z: ");
            Console.WriteLine($"max3({x}, {y}, {z}) = {s.Max3(x, y, z)}");
        }

        private void Task2_7(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 7. Двойная сумма.");
            Console.WriteLine("Сумма x и y; если попала в [10;19] — вернуть 20.");
            int x = InputHelper.ReadInt("Введите целое число x: ");
            int y = InputHelper.ReadInt("Введите целое число y: ");
            Console.WriteLine($"sum2({x}, {y}) = {s.Sum2(x, y)}");
        }

        private void Task2_9(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 9. День недели.");
            Console.WriteLine("Название дня недели по номеру 1..7 (через switch).");
            int dayNum = InputHelper.ReadIntInRange("Введите номер дня недели (1..7): ", 1, 7);
            Console.WriteLine($"day({dayNum}) = \"{s.Day(dayNum)}\"");
        }

        // ЗАДАНИЕ 3. ЦИКЛЫ
        private void RunTask3(Solutions s)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                Console.WriteLine("--- Задание 3. Циклы ---");
                Console.WriteLine("1 - Задача 1. Числа подряд");
                Console.WriteLine("3 - Задача 3. Чётные числа");
                Console.WriteLine("5 - Задача 5. Длина числа");
                Console.WriteLine("7 - Задача 7. Квадрат");
                Console.WriteLine("9 - Задача 9. Правый треугольник");
                Console.WriteLine("0 - Все задачи подряд");
                Console.WriteLine("b - Назад");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": Task3_1(s); break;
                    case "3": Task3_3(s); break;
                    case "5": Task3_5(s); break;
                    case "7": Task3_7(s); break;
                    case "9": Task3_9(s); break;
                    case "0":
                        Task3_1(s); Task3_3(s); Task3_5(s); Task3_7(s); Task3_9(s);
                        break;
                    case "b": back = true; break;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        private void Task3_1(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 1. Числа подряд.");
            Console.WriteLine("Все числа от 0 до x включительно.");
            int x = InputHelper.ReadIntInRange("Введите x (0..1000): ", 0, 1000);
            Console.WriteLine($"listNums({x}) = \"{s.ListNums(x)}\"");
        }

        private void Task3_3(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 3. Чётные числа.");
            Console.WriteLine("Все чётные числа от 0 до x включительно.");
            int x = InputHelper.ReadIntInRange("Введите x (0..1000): ", 0, 1000);
            Console.WriteLine($"chet({x}) = \"{s.Chet(x)}\"");
        }

        private void Task3_5(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 5. Длина числа.");
            Console.WriteLine("Количество знаков в числе x.");
            long x = InputHelper.ReadLong("Введите целое число x: ");
            Console.WriteLine($"numLen({x}) = {s.NumLen(x)}");
        }

        private void Task3_7(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 7. Квадрат.");
            Console.WriteLine("Квадрат из '*' размером x на x.");
            int x = InputHelper.ReadIntInRange("Введите сторону квадрата (1..50): ", 1, 50);
            Console.WriteLine("square:");
            s.Square(x);
        }

        private void Task3_9(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 9. Правый треугольник.");
            Console.WriteLine("Треугольник из '*' высотой x, выровненный по правому краю.");
            int x = InputHelper.ReadIntInRange("Введите высоту треугольника (1..50): ", 1, 50);
            Console.WriteLine("rightTriangle:");
            s.RightTriangle(x);
        }

        // ЗАДАНИЕ 4. МАССИВЫ 
        private void RunTask4(Solutions s)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                Console.WriteLine("--- Задание 4. Массивы ---");
                Console.WriteLine("1 - Задача 1. Поиск первого значения");
                Console.WriteLine("3 - Задача 3. Поиск максимального");
                Console.WriteLine("5 - Задача 5. Добавление массива в массив");
                Console.WriteLine("7 - Задача 7. Возвратный реверс");
                Console.WriteLine("9 - Задача 9. Все вхождения");
                Console.WriteLine("0 - Все задачи подряд");
                Console.WriteLine("b - Назад");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": Task4_1(s); break;
                    case "3": Task4_3(s); break;
                    case "5": Task4_5(s); break;
                    case "7": Task4_7(s); break;
                    case "9": Task4_9(s); break;
                    case "0":
                        Task4_1(s); Task4_3(s); Task4_5(s); Task4_7(s); Task4_9(s);
                        break;
                    case "b": back = true; break;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        private void Task4_1(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 1. Поиск первого значения.");
            Console.WriteLine("Индекс первого вхождения x в arr, иначе -1.");
            int[] arr = InputHelper.ReadIntArray("Введите массив arr: ");
            int x = InputHelper.ReadInt("Введите искомое значение x: ");
            Console.WriteLine($"findFirst = {s.FindFirst(arr, x)}");
        }

        private void Task4_3(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 3. Поиск максимального.");
            Console.WriteLine("Наибольшее по модулю значение массива.");
            int[] arr = InputHelper.ReadIntArray("Введите массив arr: ");
            Console.WriteLine($"maxAbs = {s.MaxAbs(arr)}");
        }

        private void Task4_5(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 5. Добавление массива в массив.");
            Console.WriteLine("Вставить ins в arr на позицию pos.");
            int[] arr = InputHelper.ReadIntArray("Введите основной массив arr: ");
            int[] ins = InputHelper.ReadIntArray("Введите вставляемый массив ins: ");
            int pos = InputHelper.ReadIntInRange($"Введите позицию вставки pos (0..{arr.Length}): ", 0, arr.Length);
            int[] result = s.Add(arr, ins, pos);
            Console.WriteLine($"add = [{JoinInts(result)}]");
        }

        private void Task4_7(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 7. Возвратный реверс.");
            Console.WriteLine("Новый массив с элементами arr в обратном порядке.");
            int[] arr = InputHelper.ReadIntArray("Введите массив arr: ");
            int[] result = s.ReverseBack(arr);
            Console.WriteLine($"reverseBack = [{JoinInts(result)}]");
        }

        private void Task4_9(Solutions s)
        {
            Console.WriteLine();
            Console.WriteLine("Задача 9. Все вхождения.");
            Console.WriteLine("Индексы всех вхождений x в arr.");
            int[] arr = InputHelper.ReadIntArray("Введите массив arr: ");
            int x = InputHelper.ReadInt("Введите искомое значение x: ");
            int[] result = s.FindAll(arr, x);
            Console.WriteLine($"findAll = [{JoinInts(result)}]");
        }

        // ВСПОМОГАТЕЛЬНЫЙ ВЫВОД
        private string JoinInts(int[] arr)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < arr.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }
                sb.Append(arr[i]);
            }
            return sb.ToString();
        }
    }
}