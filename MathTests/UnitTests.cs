using Xunit;
using MathLibrary;
using System;

namespace MathTests
{
    public class UnitTests
    {
        [Theory]
        [InlineData(0.0)]
        [InlineData(1.5)]
        [InlineData(-1.5)]
        [InlineData(Math.PI / 2)]
        [InlineData(Math.PI)]
        [InlineData(10.0)]
        public void TestSin(double x)
        {
            Assert.Equal(System.Math.Sin(x), MyMath.Sin(x), 4);
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(1.5)]
        [InlineData(-1.5)]
        [InlineData(Math.PI / 2)]
        [InlineData(Math.PI)]
        [InlineData(10.0)]
        public void TestCos(double x)
        {
            Assert.Equal(System.Math.Cos(x), MyMath.Cos(x), 4);
        }

        [Theory]
        [InlineData(1.0)]
        [InlineData(Math.E)]
        [InlineData(0.5)]
        [InlineData(10.0)]
        public void TestLn(double x)
        {
            Assert.Equal(System.Math.Log(x), MyMath.Ln(x), 4);
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(1.0)]
        [InlineData(-1.0)]
        [InlineData(2.5)]
        public void TestExp(double x)
        {
            Assert.Equal(System.Math.Exp(x), MyMath.Exp(x), 4);
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(4.0)]
        [InlineData(2.0)]
        [InlineData(100.0)]
        public void TestSqrt(double x)
        {
            Assert.Equal(System.Math.Sqrt(x), MyMath.Sqrt(x), 4);
        }

        [Theory]
        [InlineData(-3.0)]
        [InlineData(-1.5)]
        [InlineData(-0.5)]
        public void TestIntermediate_SinTimesCos(double x)
        {
            double expected = System.Math.Sin(x * x) * System.Math.Cos(2 * x);
            double actual = MyMath.Sin(x * x) * MyMath.Cos(2 * x);
            Assert.Equal(expected, actual, 4);
        }

        [Theory]
        [InlineData(-3.0)]
        [InlineData(-1.5)]
        [InlineData(-0.5)]
        public void TestIntermediate_ReciprocalLn(double x)
        {
            double arg = System.Math.Abs(x + 1);
            Assert.Equal(1.0 / System.Math.Log(arg), 1.0 / MyMath.Ln(arg), 4);
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(0.5)]
        [InlineData(2.0)]
        [InlineData(5.0)]
        public void TestIntermediate_ExpTimesLn(double x)
        {
            double expected = System.Math.Exp(-2 * x) * System.Math.Log(x * x + 1);
            double actual = MyMath.Exp(-2 * x) * MyMath.Ln(x * x + 1);
            Assert.Equal(expected, actual, 4);
        }

        [Theory]
        [InlineData(-3.0)]
        [InlineData(-1.5)]
        [InlineData(-0.5)]
        [InlineData(-2.0)]
        [InlineData(0.0)]
        [InlineData(0.5)]
        [InlineData(2.0)]
        [InlineData(5.0)]
        public void TestMainFunction(double x)
        {
            double expected;
            if (x < 0)
            {
                double lnArg = System.Math.Abs(x + 1);
                if (lnArg == 1)
                {
                    expected = double.PositiveInfinity;
                }
                else
                {
                    expected = System.Math.Sin(x * x) * System.Math.Cos(2 * x) + 1.0 / System.Math.Log(lnArg);
                }
            }
            else
            {
                expected = System.Math.Exp(-2 * x) * System.Math.Log(x * x + 1) - System.Math.Sqrt(x);
            }

            Assert.Equal(expected, MainFunction.F(x), 4);
        }
    }
}