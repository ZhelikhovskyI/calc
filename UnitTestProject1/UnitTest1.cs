using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LogisticCalculatorTests
{
    [TestClass]
    public class LogisticCalculatorTests
    {
        public static double BasicLogistic(double x, double L, double k, double x0)
        {
            return L / (1 + Math.Exp(-k * (x - x0)));
        }

        public static double LogisticDerivative(double x, double L, double k, double x0)
        {
            double exp = Math.Exp(-k * (x - x0));
            return (L * k * exp) / Math.Pow(1 + exp, 2);
        }

        public static double InverseLogistic(double y, double L, double k, double x0)
        {
            if (y <= 0 || y >= L) return double.NaN;
            return x0 - (1 / k) * Math.Log((L / y) - 1);
        }

        private const double Delta = 0.0001;

        [TestMethod]
        public void BasicLogistic_StandardParameters_ReturnsCorrectValue()
        {
            double x = 0.0, L = 1.0, k = 1.0, x0 = 0.0;
            double expected = 0.5;

            double actual = BasicLogistic(x, L, k, x0);

            Assert.AreEqual(expected, actual, Delta);
        }

        [TestMethod]
        public void BasicLogistic_AtInflectionPoint_ReturnsHalfOfL()
        {
            double x = 2.0, L = 2.0, k = 1.0, x0 = 2.0;
            double expected = 1.0;

            double actual = BasicLogistic(x, L, k, x0);

            Assert.AreEqual(expected, actual, Delta);
        }

        [TestMethod]
        public void LogisticDerivative_AtInflectionPoint_ReturnsMaximumSlope()
        {
            double x = 0.0, L = 1.0, k = 1.0, x0 = 0.0;
            double expected = 0.25;

            double actual = LogisticDerivative(x, L, k, x0);

            Assert.AreEqual(expected, actual, Delta);
        }

        [TestMethod]
        public void InverseLogistic_ValidInput_ReturnsCorrectX()
        {
            double y = 0.5, L = 1.0, k = 1.0, x0 = 0.0;
            double expected = 0.0;

            double actual = InverseLogistic(y, L, k, x0);

            Assert.AreEqual(expected, actual, Delta);
        }
    }
}