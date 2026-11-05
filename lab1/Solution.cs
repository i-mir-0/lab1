using System.Text;

namespace Lab1
{
    public class Solutions
    {
        // ЗАДАНИЕ 1. Методы

        // 1.Дробная часть
        public double Fraction(double x)
        {
            double abs = x < 0 ? -x : x;
            double result = abs - (int)abs;
            return Math.Round(result, 10);
        } 

        // 3.Букву в число
        public int CharToNum(char x)
        {
            return x - '0';
        }

        // 5.Двузначное.
        public bool Is2Digits(int x)
        {
            int abs = x < 0 ? -x : x;
            return abs >= 10 && abs <= 99;
        }

        // 7.Диапазон
        public bool IsInRange(int a, int b, int num)
        {
            int min;
            int max;
            if (a < b)
            {
                min = a;
                max = b;
            }
            else
            {
                min = b;
                max = a;
            }
            return num >= min && num <= max;
        }

        // 9.Равенство
        public bool IsEqual(int a, int b, int c)
        {
            return a == b && b == c;
        }

        // ЗАДАНИЕ 2. УСЛОВИЯ 

        // 1.Модуль числа
        public int Abs(int x)
        {
            return x < 0 ? -x : x;
        }

        // 3.Делится на 3 или на 5, но не на оба сразу
        public bool Is35(int x)
        {
            bool div3 = x % 3 == 0;
            bool div5 = x % 5 == 0;
            return (div3 || div5) && !(div3 && div5);
        }

        // 5.Тройной максимум
        public int Max3(int x, int y, int z)
        {
            int max = x;
            if (y > max)
            {
                max = y;
            }
            if (z > max)
            {
                max = z;
            }
            return max;
        }

        // 7.Сумма; если в [10;19] — вернуть 20.
        public int Sum2(int x, int y)
        {
            int sum = x + y;
            if (sum >= 10 && sum <= 19)
            {
                return 20;
            }
            return sum;
        }

        // 9.День недели через switch
        public string Day(int x)
        {
            switch (x)
            {
                case 1: return "понедельник";
                case 2: return "вторник";
                case 3: return "среда";
                case 4: return "четверг";
                case 5: return "пятница";
                case 6: return "суббота";
                case 7: return "воскресенье";
                default: return "это не день недели";
            }
        }

        // ЗАДАНИЕ 3. ЦИКЛЫ

        // 1.Числа подряд: "0 1 2 ... x".
        public string ListNums(int x)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i <= x; i++)
            {
                if (i > 0)
                {
                    sb.Append(' ');
                }
                sb.Append(i);
            }
            return sb.ToString();
        }

        // 3.Чётные числа: "0 2 4 ... <= x".
        public string Chet(int x)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i <= x; i += 2)
            {
                if (i > 0)
                {
                    sb.Append(' ');
                }
                sb.Append(i);
            }
            return sb.ToString();
        }

        // 5.Длина числа (количество знаков).
        public int NumLen(long x)
        {
            if (x < 0)
            {
                x = -x;
            }
            int len = 1;
            while (x >= 10)
            {
                x /= 10;
                len++;
            }
            return len;
        }

        // 7.Квадрат из '*' x на x.
        public void Square(int x)
        {
            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < x; j++)
                {
                    Console.Write('*');
                }
                Console.WriteLine();
            }
        }

        // 9.Правый треугольник высотой x.
        public void RightTriangle(int x)
        {
            for (int i = 1; i <= x; i++)
            {
                for (int s = 0; s < x - i; s++)
                {
                    Console.Write(' ');
                }
                for (int j = 0; j < i; j++)
                {
                    Console.Write('*');
                }
                Console.WriteLine();
            }
        }

        // ЗАДАНИЕ 4. МАССИВЫ 

        // 1. Индекс первого вхождения x или -1
        public int FindFirst(int[] arr, int x)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == x)
                {
                    return i;
                }
            }
            return -1;
        }

        // 3. Наибольшее по модулю значение
        public int MaxAbs(int[] arr)
        {
            int best = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                int absCurrent = arr[i] < 0 ? -arr[i] : arr[i];
                int absBest = best < 0 ? -best : best;
                if (absCurrent > absBest)
                {
                    best = arr[i];
                }
            }
            return best;
        }

        // 5. Вставить ins в arr на позицию pos
        public int[] Add(int[] arr, int[] ins, int pos)
        {
            int[] result = new int[arr.Length + ins.Length];
            int k = 0;

            for (int i = 0; i < pos; i++)
            {
                result[k] = arr[i];
                k++;
            }
            for (int i = 0; i < ins.Length; i++)
            {
                result[k] = ins[i];
                k++;
            }
            for (int i = pos; i < arr.Length; i++)
            {
                result[k] = arr[i];
                k++;
            }
            return result;
        }

        // 7. Новый массив в обратном порядке
        public int[] ReverseBack(int[] arr)
        {
            int[] result = new int[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                result[i] = arr[arr.Length - 1 - i];
            }
            return result;
        }

        // 9. Индексы всех вхождений x
        public int[] FindAll(int[] arr, int x)
        {
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == x)
                {
                    count++;
                }
            }

            int[] result = new int[count];
            int k = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == x)
                {
                    result[k] = i;
                    k++;
                }
            }
            return result;
        }
    }
}
