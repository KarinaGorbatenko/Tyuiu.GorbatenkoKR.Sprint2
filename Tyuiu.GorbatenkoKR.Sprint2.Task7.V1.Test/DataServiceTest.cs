using Tyuiu.GorbatenkoKR.Sprint2.Task7.V1.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint2.Task7.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly DataService ds = new DataService();

        [TestMethod]
        public void TestMethod1()
        {
            double x = 0;
            double y = 1;

            bool result = ds.CheckDotInShadedArea(x, y);

            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void TestMethod2()
        {
            double x = 0;
            double y = 0.5;

            bool result = ds.CheckDotInShadedArea(x, y);

            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void TestMethod3()
        {
            double x = 0.5;
            double y = 0.5;

            bool result = ds.CheckDotInShadedArea(x, y);

            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void TestMethod4()
        {
            double x = 0;
            double y = -0.5;

            bool result = ds.CheckDotInShadedArea(x, y);

            Assert.AreEqual(false, result);
        }

        [TestMethod]
        public void TestMethod5()
        {
            double x = 1;
            double y = 1;

            bool result = ds.CheckDotInShadedArea(x, y);

            Assert.AreEqual(false, result);
        }

        [TestMethod]
        public void TestMethod6()
        {
            double x = -0.5;
            double y = 0.5;

            bool result = ds.CheckDotInShadedArea(x, y);

            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void TestMethod7()
        {
            double x = 0.8;
            double y = 0.5;

            bool result = ds.CheckDotInShadedArea(x, y);

            Assert.AreEqual(false, result);
        }
    }
}

