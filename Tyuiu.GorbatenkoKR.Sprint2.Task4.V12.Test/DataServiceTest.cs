using Tyuiu.GorbatenkoKR.Sprint2.Task4.V12.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint2.Task4.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            double x = 9;
            double y = 1;

            double expected = Math.Pow(7 + 2 / Math.Pow(y, 2), x);
            double actual = ds.Calculate(x, y);

            Assert.AreEqual(expected, actual, 0.001);
        }

        [TestMethod]
        public void TestMethod2()
        {
            DataService ds = new DataService();

            double x = 4;
            double y = 2;

            double expected =
                (3 * Math.Pow(x, 2) - Math.Pow(Math.Cos(y), 2) + 10) /
                (Math.Pow(y, 2) - Math.Pow(Math.Sin(x), 2) + 12);

            double actual = ds.Calculate(x, y);

            Assert.AreEqual(expected, actual, 0.001);
        }

        [TestMethod]
        public void TestMethod3()
        {
            DataService ds = new DataService();

            double x = 1;
            double y = 1;

            double expected =
                (3 * Math.Pow(x, 2) - Math.Pow(Math.Cos(y), 2) + 10) /
                (Math.Pow(y, 2) - Math.Pow(Math.Sin(x), 2) + 12);

            double actual = ds.Calculate(x, y);

            Assert.AreEqual(expected, actual, 0.001);
        }
    }
}
    

