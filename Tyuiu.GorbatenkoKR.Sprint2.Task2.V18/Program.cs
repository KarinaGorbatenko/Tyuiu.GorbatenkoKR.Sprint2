using Tyuiu.GorbatenkoKR.Sprint2.Task2.V18.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();
        Console.Title = "Спринт #2 | Выполнила: Горбатенко К. Р. | ИСПБ-26-1";

        Console.WriteLine("************************************************");
        Console.WriteLine("* Спринт #2");
        Console.WriteLine("* Тема: Оператор if — полная и короткая форма записи");
        Console.WriteLine("* Задание #2.2");
        Console.WriteLine("* Вариант #18");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1");
        Console.WriteLine("************************************************");
        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Определить, находится ли точка с координатами");
        Console.WriteLine("* X и Y в закрашенной области.");
        Console.WriteLine("************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
        Console.WriteLine("************************************************");

        int x, y;

        Console.WriteLine("Введите значение X:");
        x = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Введите значение Y:");
        y = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:");
        Console.WriteLine("************************************************");

        Console.WriteLine(ds.CheckDotInShadedArea(x, y));

        Console.WriteLine("************************************************");

        Console.ReadKey();
    }
}

