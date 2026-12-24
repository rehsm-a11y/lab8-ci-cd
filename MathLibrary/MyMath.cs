using System;

namespace MathLibrary
{
    public static class MyMath
    {
        private const double PI = 3.14159265358979323846;

        public static double Abs(double x) => x < 0 ? -x : x;

        public static double Sqrt(double x)
        {
            if (x < 0) throw new ArgumentException("Корень из отрицательного числа");
            if (x == 0) return 0;
            double res = x;
            for (int i = 0; i < 60; i++)
                res = 0.5 * (res + x / res);
            return res;
        }

        public static double Exp(double x)
        {
            double sum = 1.0;
            double term = 1.0;
            for (int i = 1; i < 40; i++)
            {
                term *= x / i;
                sum += term;
            }
            return sum;
        }

        public static double Sin(double x)
        {
            x = x % (2 * PI);
            if (x > PI) x -= 2 * PI;
            if (x < -PI) x += 2 * PI;

            double sum = 0;
            double term = x;
            for (int n = 1; n <= 15; n++)
            {
                sum += term;
                term *= -x * x / (2.0 * n * (2 * n + 1));
            }
            return sum;
        }

        public static double Cos(double x)
        {
            x = x % (2 * PI);
            if (x > PI) x -= 2 * PI;
            if (x < -PI) x += 2 * PI;

            double sum = 1;
            double term = 1;
            for (int n = 1; n <= 15; n++)
            {
                term *= -x * x / ((2.0 * n - 1) * (2 * n));
                sum += term;
            }
            return sum;
        }

        public static double Ln(double x)
        {
            if (x <= 0) throw new ArgumentException("Логарифм только для x > 0");

            double y = (x - 1) / (x + 1);
            double sum = 0;
            double term = y;
            for (int n = 1; n <= 40; n++)
            {
                sum += term / (2 * n - 1);
                term *= y * y;
            }
            return 2 * sum;
        }
    }
}