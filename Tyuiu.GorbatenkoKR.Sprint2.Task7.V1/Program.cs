using Tyuiu.GorbatenkoKR.Sprint2.Task7.V1.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #2 | Выполнила: Горбатенко К. Р. | ИСПБ-26-1";

        Console.WriteLine("****************************************************************");
        Console.WriteLine("* Спринт #2");
        Console.WriteLine("* Тема: Логические операции");
        Console.WriteLine("* Задание #2.7");
        Console.WriteLine("* Вариант #1");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1");
        Console.WriteLine("****************************************************************");
        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Написать программу на C#, которая запрашивает исходные");
        Console.WriteLine("* данные (вещественные значения) и вычисляет, находится ли");
        Console.WriteLine("* точка с координатами X, Y в заштрихованной области.");
        Console.WriteLine("****************************************************************");

        Console.WriteLine();
        Console.WriteLine("****************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
        Console.WriteLine("****************************************************************");

        Console.WriteLine("* Область ограничена единичной окружностью");
        Console.WriteLine("* и прямыми y = x, y = -x.");
        Console.WriteLine("* Условие: x^2 + y^2 <= 1 и y >= |x|.");
        Console.WriteLine("****************************************************************");

        double x, y;

        Console.WriteLine("Введите значение X:");
        x = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите значение Y:");
        y = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine();
        Console.WriteLine("****************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:");
        Console.WriteLine("****************************************************************");

        bool result = ds.CheckDotInShadedArea(x, y);

        Console.WriteLine("Точка находится в заштрихованной области: " + result);

        Console.WriteLine("****************************************************************");

        Console.ReadKey();
    }
}
