using Tyuiu.GorbatenkoKR.Sprint2.Task5.V3.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint2.Task5.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string expected = "понедельник";
            string actual = ds.FindDayName(1);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestMethod2()
        {
            DataService ds = new DataService();

            string expected = "вторник";
            string actual = ds.FindDayName(2);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestMethod3()
        {
            DataService ds = new DataService();

            string expected = "среда";
            string actual = ds.FindDayName(3);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestMethod4()
        {
            DataService ds = new DataService();

            string expected = "четверг";
            string actual = ds.FindDayName(4);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestMethod5()
        {
            DataService ds = new DataService();

            string expected = "пятница";
            string actual = ds.FindDayName(5);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestMethod6()
        {
            DataService ds = new DataService();

            string expected = "суббота";
            string actual = ds.FindDayName(6);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestMethod7()
        {
            DataService ds = new DataService();

            string expected = "воскресенье";
            string actual = ds.FindDayName(7);

            Assert.AreEqual(expected, actual);
        }
    }
}
