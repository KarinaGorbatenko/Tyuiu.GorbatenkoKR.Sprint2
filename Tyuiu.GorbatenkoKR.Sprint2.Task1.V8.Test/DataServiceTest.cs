using Tyuiu.GorbatenkoKR.Sprint2.Task1.V8.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint2.Task1.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLogicOperations()
        {
            DataService ds = new DataService();

            int a = 15;
            int b = 16;
            int c = 14;
            int d = 335;

            bool[] expected =
            {
                true,
                false,
                true,
                false,
                false,
                false
            };

            var res = ds.GetLogicOperations(a, b, c, d);

            CollectionAssert.AreEqual(expected, res);
        }
    }
}
