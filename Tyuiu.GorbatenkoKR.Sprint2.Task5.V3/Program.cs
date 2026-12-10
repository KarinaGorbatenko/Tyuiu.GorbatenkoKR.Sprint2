using Tyuiu.GorbatenkoKR.Sprint2.Task5.V3.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #2 | Выполнила: Горбатенко К. Р. | ИСПБ-26-1";

        Console.WriteLine("************************************************************");
        Console.WriteLine("* Спринт #2");
        Console.WriteLine("* Тема: Оператор switch");
        Console.WriteLine("* Задание #2.5");
        Console.WriteLine("* Вариант #3");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1");
        Console.WriteLine("************************************************************");
        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Составить программу, которая в зависимости от порядкового");
        Console.WriteLine("* номера дня недели (1, 2, ..., 7) выводит на экран его");
        Console.WriteLine("* название (понедельник, вторник, ..., воскресенье).");
        Console.WriteLine("************************************************************");

        Console.WriteLine();
        Console.WriteLine("************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
        Console.WriteLine("************************************************************");
        Console.WriteLine("* 1 - понедельник");
        Console.WriteLine("* 2 - вторник");
        Console.WriteLine("* 3 - среда");
        Console.WriteLine("* 4 - четверг");
        Console.WriteLine("* 5 - пятница");
        Console.WriteLine("* 6 - суббота");
        Console.WriteLine("* 7 - воскресенье");
        Console.WriteLine("************************************************************");

        int number;

        Console.WriteLine("Введите номер дня недели (1-7):");
        number = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine();
        Console.WriteLine("************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:");
        Console.WriteLine("************************************************************");

        Console.WriteLine("* " + ds.FindDayName(number));

        Console.WriteLine("************************************************************");

        Console.ReadKey();
    }
}

