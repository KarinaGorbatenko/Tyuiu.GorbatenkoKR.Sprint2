using Tyuiu.GorbatenkoKR.Sprint2.Task6.V3.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint2.Task6.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            Assert.AreEqual("понедельник", ds.FindDayName(1));
        }

        [TestMethod]
        public void TestMethod2()
        {
            DataService ds = new DataService();
            Assert.AreEqual("вторник", ds.FindDayName(2));
        }

        [TestMethod]
        public void TestMethod3()
        {
            DataService ds = new DataService();
            Assert.AreEqual("среда", ds.FindDayName(3));
        }

        [TestMethod]
        public void TestMethod4()
        {
            DataService ds = new DataService();
            Assert.AreEqual("четверг", ds.FindDayName(4));
        }

        [TestMethod]
        public void TestMethod5()
        {
            DataService ds = new DataService();
            Assert.AreEqual("пятница", ds.FindDayName(5));
        }

        [TestMethod]
        public void TestMethod6()
        {
            DataService ds = new DataService();
            Assert.AreEqual("суббота", ds.FindDayName(6));
        }

        [TestMethod]
        public void TestMethod7()
        {
            DataService ds = new DataService();
            Assert.AreEqual("воскресенье", ds.FindDayName(7));
        }
    }
}
    

