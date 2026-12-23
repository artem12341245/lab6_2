namespace lab6_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            try
            {
                MyFrac f1 = ReadFractionWithRetry("перший");
                MyFrac f2 = ReadFractionWithRetry("другий");

                f1 = NormalizeSignWithAutoFix(f1);
                f2 = NormalizeSignWithAutoFix(f2);

                int n = ReadIntWithRetry("Введіть значення n для останніх двох завдань:");

                Console.WriteLine("Вами було введено дроби:");
                Console.WriteLine(f1);
                Console.WriteLine(f2);

                Console.WriteLine("Ваші дроби з виділеною цілою частиною:");
                Console.WriteLine(f1.ToStringWithIntPart());
                Console.WriteLine(f2.ToStringWithIntPart());

                Console.WriteLine("Ваші дроби як дійсні значення:");
                Console.WriteLine(f1.DoubleValue());
                Console.WriteLine(f2.DoubleValue());

                Console.WriteLine("Результат додавання ваших дробів:");
                Console.WriteLine((f1 + f2).Normalize());

                Console.WriteLine("Результат віднімання ваших дробів:");
                Console.WriteLine((f1 - f2).Normalize());

                Console.WriteLine("Результат множення ваших дробів:");
                Console.WriteLine((f1 * f2).Normalize());

                Console.WriteLine("Результат ділення ваших дробів:");
                try
                {
                    Console.WriteLine((f1 / f2).Normalize());
                }
                catch (ZeroDivisionFractionException ex)
                {
                    Console.WriteLine(ex.Message + " Замінюємо другий дріб на 1/1.");
                    f2 = new MyFrac(1, 1);
                    Console.WriteLine((f1 / f2).Normalize());
                }

                Console.WriteLine("Результат 1/(1*2) + 1/(2*3) + 1/(3*4) + ... + 1/(n*(n+1)):");
                try
                {
                    Console.WriteLine(CalcExpr1(n).Normalize());
                }
                catch (InvalidSeriesBoundException ex)
                {
                    Console.WriteLine(ex.Message + " Змінюємо n на 1.");
                    Console.WriteLine(CalcExpr1(1).Normalize());
                }

                Console.WriteLine("Результат (1 - 1/4)*(1 - 1/9)*(1 - 1/16)*...*(1 - 1/n^2):");
                try
                {
                    Console.WriteLine(CalcExpr2(n).Normalize());
                }
                catch (InvalidSeriesBoundException ex)
                {
                    Console.WriteLine(ex.Message + " Змінюємо n на 2.");
                    Console.WriteLine(CalcExpr2(2).Normalize());
                }
            }
            catch (FatalFractionException ex)
            {
                Console.WriteLine("Критична помилка: " + ex.Message + " Роботу програми завершено.");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine("Переповнення типу при обчисленнях: " + ex.Message + " Роботу програми завершено.");
            }
        }

        static MyFrac ReadFractionWithRetry(string label)
        {
            while (true)
            {
                long nom = ReadLongWithRetry($"Введіть чисельник для {label} дробу:");
                long denom = ReadLongWithRetry($"Введіть знаменник для {label} дробу:");

                try
                {
                    return new MyFrac(nom, denom);
                }
                catch (ZeroDenominatorException ex)
                {
                    Console.WriteLine(ex.Message + " Спробуйте ще раз.");
                }
            }
        }

        static long ReadLongWithRetry(string prompt)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                string input = Console.ReadLine();

                if (long.TryParse(input, out long value))
                {
                    return value;
                }

                Console.WriteLine("Некоректне ціле число (або вихід за межі long). Спробуйте ще раз.");
            }
        }

        static int ReadIntWithRetry(string prompt)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                Console.WriteLine("Некоректне значення n. Спробуйте ще раз.");
            }
        }

        static void EnsurePositiveDenominator(MyFrac frac)
        {
            if (frac.Denom < 0)
            {
                throw new NegativeDenominatorException();
            }
        }

        static MyFrac NormalizeSignWithAutoFix(MyFrac frac)
        {
            try
            {
                EnsurePositiveDenominator(frac);
                return frac;
            }
            catch (NegativeDenominatorException ex)
            {
                Console.WriteLine(ex.Message + " Виконується автовиправлення знаку.");
                return new MyFrac(-frac.Nom, -frac.Denom);
            }
        }

        static MyFrac CalcExpr1(int n)
        {
            if (n < 1)
            {
                throw new InvalidSeriesBoundException("Для суми ряду потрібно n >= 1.");
            }

            MyFrac result = new MyFrac(0, 1);
            for (int i = 1; i <= n; i++)
            {
                long denom = (long)i * (i + 1);
                result = result + new MyFrac(1, denom);
            }
            return result;
        }

        static MyFrac CalcExpr2(int n)
        {
            if (n < 2)
            {
                throw new InvalidSeriesBoundException("Для добутку потрібно n >= 2.");
            }

            MyFrac result = new MyFrac(1, 1);
            MyFrac one = new MyFrac(1, 1);
            for (int i = 2; i <= n; i++)
            {
                long sq = (long)i * i;
                MyFrac term = one - new MyFrac(1, sq);
                result = result * term;
            }
            return result;
        }
    }
}

