using Tyuiu.GorbatenkoKR.Sprint2.Task1.V8.Lib;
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
        Console.WriteLine("* Задание #2.1");
        Console.WriteLine("* Вариант #8");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1");
        Console.WriteLine("****************************************************************");
        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Написать программу из операций сравнения и логических операций,");
        Console.WriteLine("* которая вернет логическую последовательность:");
        Console.WriteLine("* True, False, True, False, False.");
        Console.WriteLine("****************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
        Console.WriteLine("****************************************************************");

        int a = 15;
        int b = 16;
        int c = 14;
        int d = 335;

        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);
        Console.WriteLine("c = " + c);
        Console.WriteLine("d = " + d);

        Console.WriteLine("****************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:");
        Console.WriteLine("****************************************************************");

        bool[] res = ds.GetLogicOperations(a, b, c, d);

        foreach (bool value in res)
        {
            Console.WriteLine(value);
        }

        Console.WriteLine("****************************************************************");

        Console.ReadKey();
    }
}







