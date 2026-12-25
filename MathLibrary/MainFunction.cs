namespace MathLibrary
{
    public static class MainFunction
    {
        public static double F(double x)
        {
            if (x < 0)
            {
                double lnArg = MyMath.Abs(x + 1);
                if (lnArg <= 0) return double.NaN;
                return MyMath.Sin(x * x) * MyMath.Cos(2 * x) + 1.0 / MyMath.Ln(lnArg);
            }
            else
            {
                return MyMath.Exp(-2 * x) * MyMath.Ln(x * x - 1) - MyMath.Sqrt(x);
            }
        }
    }
}
