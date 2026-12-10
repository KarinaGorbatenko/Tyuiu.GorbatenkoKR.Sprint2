using Tyuiu.GorbatenkoKR.Sprint2.Task3.V30.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint2.Task3.V30.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            double[] x =
            {
            2,
            0,
            1,
            -1,
            -35
        };

            double[] expected =
            {
            18,
            2,
            2,
            0.5,
            -384.971
        };

            for (int i = 0; i < x.Length; i++)
            {
                var res = ds.Calculate(x[i]);
                Assert.AreEqual(expected[i], res, 0.001);
            }
        }
    }
}

