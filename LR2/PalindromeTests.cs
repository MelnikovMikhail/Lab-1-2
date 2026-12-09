using System;
using LR2.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LR2.Tests
{
    [TestClass]
    public class PalindromeTests
    {
        [DataTestMethod]
        [DataRow("level", true)]
        [DataRow("hello", false)]
        [DataRow("", true)]
        [DataRow("a", true)]
        [DataRow("RaceCar", true)]
        [DataRow("A man, a plan, a canal: Panama", true)]
        [DataRow("А роза упала на лапу Азора", true)]
        [DataRow("12321", true)]
        [DataRow("12345", false)]
        [DataRow("дед", true)]
        [DataRow("казак", true)]
        [DataRow("шалаш", true)]
        [DataRow("топот", true)]
        [DataRow("комок", true)]
        [DataRow("заказ", true)]
        [DataRow("доход", true)]
        [DataRow("радар", true)]
        public void IsPalindrome_ReturnsExpectedValue(string value, bool expected)
        {
            Assert.AreEqual(expected, new Palindrome(value).IsPalindrome());
        }

        [TestMethod]
        public void Constructor_RejectsNull()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new Palindrome(null));
        }
    }
}
