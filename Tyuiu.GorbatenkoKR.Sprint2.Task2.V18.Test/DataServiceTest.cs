using Tyuiu.GorbatenkoKR.Sprint2.Task2.V18.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint2.Task2.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea()
        {
            DataService ds = new DataService();

            Assert.AreEqual(true, ds.CheckDotInShadedArea(3, 3));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(1, 1));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(12, 4));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(15, 15));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(7, 12));
        }
    }
}

