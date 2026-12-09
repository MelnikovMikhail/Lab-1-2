using System;

namespace LR2.Core
{
    public class Lcm
    {
        public int A { get; }
        public int B { get; }

        public Lcm(int a, int b)
        {
            if (a <= 0)
                throw new ArgumentOutOfRangeException(nameof(a), "Число a должно быть положительным");
            if (b <= 0)
                throw new ArgumentOutOfRangeException(nameof(b), "Число b должно быть положительным");

            A = a;
            B = b;
        }

        // алгоритм евклида для нахождения НОД
        private static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int remainder = a % b;
                a = b;
                b = remainder;
            }
            return a;
        }

        // деление выполняется до умножения, результат хранится в long
        public long Compute() => (long)(A / Gcd(A, B)) * B;
    }
}
