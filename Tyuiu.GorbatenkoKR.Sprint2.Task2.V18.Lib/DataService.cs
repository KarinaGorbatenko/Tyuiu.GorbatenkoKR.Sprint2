using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.GorbatenkoKR.Sprint2.Task2.V18.Lib
{
    public class DataService : ISprint2Task2V18
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            if (x < 1 || x > 15 || y < 1 || y > 15)
                return false;
            if (y == 3 || y == 4)
            {
                return (x >= 3 && x <= 5) || x == 12;
            }

            if (y == 5)
            {
                return (x >= 3 && x <= 8) || x == 12;
            }

            if (y == 6 || y == 7)
            {
                return (x >= 2 && x <= 8) ||
                       (x >= 12 && x <= 13);
            }

            if (y == 8)
            {
                return x >= 6 && x <= 13;
            }

            if (y == 9)
            {
                return x >= 6 && x <= 12;
            }

            if (y == 10)
            {
                return (x >= 6 && x <= 7) ||
                       (x >= 11 && x <= 12);
            }

            if (y == 11)
            {
                return (x >= 3 && x <= 7) ||
                       (x >= 11 && x <= 12);
            }

            if (y == 12)
            {
                return x == 7;
            }

            return false;


        }
    }
}
