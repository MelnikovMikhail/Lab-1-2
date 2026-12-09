using System;
using LR2.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LR2.Tests
{
    [TestClass]
    public class LcmTests
    {
        [DataTestMethod]
        [DataRow(1, 1, 1L)]
        [DataRow(3, 5, 15L)]
        [DataRow(4, 2, 4L)]
        [DataRow(7, 7, 7L)]
        [DataRow(12, 18, 36L)]
        [DataRow(int.MaxValue, int.MaxValue - 1, 4611686011984936962L)]
        public void Compute_ReturnsExpectedValue(int a, int b, long expected)
        {
            Assert.AreEqual(expected, new Lcm(a, b).Compute());
        }

        [DataTestMethod]
        [DataRow(0, 5)]
        [DataRow(-3, 5)]
        [DataRow(5, 0)]
        [DataRow(5, -3)]
        public void Constructor_RejectsNonPositiveNumbers(int a, int b)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Lcm(a, b));
        }

        [TestMethod]
        public void Compute_MatchesBruteForceForSmallNumbers()
        {
            for (int a = 1; a <= 30; a++)
                for (int b = 1; b <= 30; b++)
                {
                    long expected = Math.Max(a, b);
                    while (expected % a != 0 || expected % b != 0)
                        expected++;

                    long result = new Lcm(a, b).Compute();
                    Assert.AreEqual(expected, result);
                    Assert.AreEqual(0L, result % a);
                    Assert.AreEqual(0L, result % b);
                    Assert.AreEqual(result, new Lcm(b, a).Compute());
                }
        }
    }
}
