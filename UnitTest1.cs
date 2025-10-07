
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ConsoleApp2;  // підключаємо основний проект

namespace ConsoleApp2Test
{
    [TestClass]
    public class UnitTest2
    {
        [TestMethod]
        public void TestDigits_357()
        {
            var result = Program.GetDigits(357);

            Assert.AreEqual(6, result.Item1); // перша цифра
            Assert.AreEqual(7, result.Item2); // остання цифра
        }

        [TestMethod]
        public void TestDigits_905()
        {
            var result = Program.GetDigits(905);

            Assert.AreEqual(9, result.Item1);
            Assert.AreEqual(5, result.Item2);
        }
    }
}

