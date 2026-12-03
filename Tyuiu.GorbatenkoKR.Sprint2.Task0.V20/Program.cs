using Tyuiu.GorbatenkoKR.Sprint2.Task0.V20.Lib;
// See https://aka.ms/new-console-template for more information
  class Program

  {

      static void Main(string[] args)

    {
        Console.WriteLine("****************************************************************");
        Console.WriteLine("* Спринт #2");
        Console.WriteLine("* Тема: Операции сравнения");
        Console.WriteLine("* Задание #2.0");
        Console.WriteLine("* Вариант #20");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1");
        Console.WriteLine("****************************************************************");
        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Написать программу из операций сравнения");
        Console.WriteLine("* и арифметических выражений, которая вернет");
        Console.WriteLine("* логическую последовательность:");
        Console.WriteLine("* (True, False, True, False, True, False)");
        Console.WriteLine("* при x = 1075, y = 275");
        Console.WriteLine("****************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");

        Console.WriteLine("* x = 1075");
        Console.WriteLine("* y = 275");
        Console.WriteLine("****************************************************************");

        int x = 1075;
        int y = 275;

        DataService ds = new DataService();
        Console.WriteLine("* РЕЗУЛЬТАТ:");
        Console.WriteLine("****************************************************************");

        bool[] res = ds.GetCompareOperations(x, y);

        Console.WriteLine("(" + string.Join(", ", res) + ")");
        Console.WriteLine("****************************************************************");
        Console.ReadKey();

    }

}
