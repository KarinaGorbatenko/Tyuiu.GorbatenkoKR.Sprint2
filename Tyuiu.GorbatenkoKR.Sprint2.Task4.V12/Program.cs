using Tyuiu.GorbatenkoKR.Sprint2.Task4.V12.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #2 | Выполнила: Горбатенко К. Р. | ИСПБ-26-1";

        Console.WriteLine("****************************************************************");
        Console.WriteLine("* Спринт #2                                                    *");
        Console.WriteLine("* Тема: Тернарный оператор                                     *");
        Console.WriteLine("* Задание #4                                                   *");
        Console.WriteLine("* Вариант #12                                                  *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1                     *");
        Console.WriteLine("****************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                     *");
        Console.WriteLine("* Вычислить значение функции Z с использованием тернарного    *");
        Console.WriteLine("* оператора. Пользователь вводит значения X и Y.              *");
        Console.WriteLine("* Результат округлить до трех знаков после запятой.            *");
        Console.WriteLine("****************************************************************");
        Console.WriteLine("* ФОРМУЛА:                                                     *");
        Console.WriteLine("* Если sqrt(X) > Y * 2:                                        *");
        Console.WriteLine("* Z = (7 + 2 / Y^2)^X                                         *");
        Console.WriteLine("* Иначе:                                                       *");
        Console.WriteLine("* Z = (3*X^2 - cos(Y)^2 + 10) /                                *");
        Console.WriteLine("*     (Y^2 - sin(X)^2 + 12)                                    *");
        Console.WriteLine("****************************************************************");

        double x, y;

        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                             *");
        Console.WriteLine("****************************************************************");

        Console.Write("Введите значение X: ");
        x = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите значение Y: ");
        y = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("****************************************************************");
        Console.WriteLine("* ВВЕДЕННЫЕ ДАННЫЕ:                                            *");
        Console.WriteLine("* X = " + x);
        Console.WriteLine("* Y = " + y);
        Console.WriteLine("****************************************************************");

        Console.WriteLine("* РЕЗУЛЬТАТ:                                                   *");
        Console.WriteLine("****************************************************************");

        if (x >= 0)
        {
            Console.WriteLine("* Z = " + ds.Calculate(x, y));
        }
        else
        {
            Console.WriteLine("* Ошибка: X должен быть неотрицательным.");
        }

        Console.WriteLine("****************************************************************");

        Console.ReadKey();
    }
}
