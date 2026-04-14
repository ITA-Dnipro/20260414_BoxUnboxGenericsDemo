using System.Collections;
using System.Diagnostics;

namespace _20260414_BoxUnboxGenericsDemo
{
    internal class Program
    {
        const int MaxStackSize = 100;

        const int MaxListSize = 10000000;

        static void Main(string[] args)
        {
            // DemoBoxUnbox();

            // DemoStack();

            //DemoStackGen();

            {
                Console.ForegroundColor = ConsoleColor.Cyan;

                ArrayList lst1 = new ArrayList();

                Stopwatch swAdd = Stopwatch.StartNew();

                for (int i = 0; i < MaxListSize; i++)
                {
                    lst1.Add(i + 1);    // Boxing occurs here for the integer
                }

                swAdd.Stop();

                Console.WriteLine($"Add time ArrayList (Boxing): {swAdd.ElapsedTicks}Ticks ({swAdd.ElapsedMilliseconds}msec)");

                int sum = 0;

                Stopwatch swSum = Stopwatch.StartNew();

                for (int i = 0; i < MaxListSize; i++)
                {
                    sum += (int)lst1[i];    // Unboxing occurs here for the integer
                }

                swSum.Stop();

                Console.WriteLine($"Sum time ArrayList (Unboxing): {swSum.ElapsedTicks}Ticks ({swSum.ElapsedMilliseconds}msec)");
            }

            {
                Console.ForegroundColor = ConsoleColor.Red;
                List<int> lst1 = new List<int>();

                Stopwatch swAdd = Stopwatch.StartNew();

                for (int i = 0; i < MaxListSize; i++)
                {
                    lst1.Add(i + 1);    // Boxing occurs here for the integer
                }

                swAdd.Stop();

                Console.WriteLine($"Add time List: {swAdd.ElapsedTicks}Ticks ({swAdd.ElapsedMilliseconds}msec)");

                int sum = 0;

                Stopwatch swSum = Stopwatch.StartNew();

                for (int i = 0; i < MaxListSize; i++)
                {
                    sum += (int)lst1[i];    // Unboxing occurs here for the integer
                }

                swSum.Stop();

                Console.WriteLine($"Sum time List: {swSum.ElapsedTicks}Ticks ({swSum.ElapsedMilliseconds}msec)");
            }

        }

        private static void DemoStackGen()
        {
            Console.ForegroundColor = ConsoleColor.Gray;

            StackGen<int> s1 = new StackGen<int>(MaxStackSize);

            //s1.Push(12.3);    // compile-time error: Cannot convert double to int

            for (int i = 0; i < MaxStackSize; i++)
            {
                s1.Push(i);
            }

            while (!s1.Empty)
            {
                int item = (int)s1.Pop();
                Console.Write($"{item} ");
            }
            Console.WriteLine();

            StackGen<double> s2 = new StackGen<double>(MaxStackSize);

            s2.Push(123);

            for (double i = 0.0; i < MaxStackSize / 2; i += 1.3)
            {
                s2.Push(i);
            }

            Console.ForegroundColor = ConsoleColor.Green;

            while (!s2.Empty)
            {
                double item = s2.Pop();
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }

        private static void DemoStack()
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Stack s1 = new Stack(MaxStackSize);

            for (int i = 0; i < MaxStackSize; i++)
            {
                s1.Push(i);    // Boxing occurs here for each integer
            }

            while (!s1.Empty)
            {
                int item = (int)s1.Pop();    // Unboxing occurs here for each integer
                Console.Write($"{item} ");
            }
            Console.WriteLine();

            Stack s2 = new Stack(MaxStackSize);

            // s2.Push(123);    // Invalid Cast Exception: Cannot convert int to double

            for (double i = 0.0; i < MaxStackSize / 2; i += 1.3)
            {
                s2.Push(i);    // Boxing occurs here for each integer
            }

            Console.ForegroundColor = ConsoleColor.Green;

            while (!s2.Empty)
            {
                double item = (double)s2.Pop();    // Unboxing occurs here for each integer
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }

        private static void DemoBoxUnbox()
        {
            int k = 10;
            object o1 = k; // Boxing

            int kCopy = (int)o1; // Unboxing
        }
    }
}
