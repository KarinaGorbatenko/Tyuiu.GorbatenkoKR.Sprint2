using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.GorbatenkoKR.Sprint2.Task1.V8.Lib
{
    public class DataService : ISprint2Task1V8
    {
        public bool[] GetLogicOperations(int a, int b, int c, int d)
        {
            bool[] result =
            {
                !(a + c == b + c),
                (a < b) & (c > d),
                (a + c <= b + c) || (c + d >= d + d),
                (a + d != b + d) && false,
                false | false,
                false ^ false
            };

            return result;
        }
    }
}
