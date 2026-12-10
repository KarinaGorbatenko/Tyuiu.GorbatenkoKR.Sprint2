using Tyuiu.GorbatenkoKR.Sprint2.Task3.V30.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #2 | Выполнила: Горбатенко К. Р. | ИСПБ-26-1";

        Console.WriteLine("****************************************************");
        Console.WriteLine("* Спринт #2");
        Console.WriteLine("* Тема: Вложенные операторы if - else");
        Console.WriteLine("* Задание #3");
        Console.WriteLine("* Вариант #30");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1");
        Console.WriteLine("****************************************************");

        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Вычислить значение функции Y с использованием");
        Console.WriteLine("* вложенных операторов if-else.");
        Console.WriteLine("* Округлить результат до трех знаков после запятой.");

        Console.WriteLine("* ФОРМУЛА:");
        Console.WriteLine("* y = x * ((x + 1) / (x - 1))^x, если x > 1");
        Console.WriteLine("* y = (x^2 - cos(x^2) - 3) /");
        Console.WriteLine("*     (x^2 - sin(x^2) - 2), если x = 0");
        Console.WriteLine("* y = (1 + 1/x^2)^x, если -34 < x < 2");
        Console.WriteLine("* y = x + 10*x - (1/x), если x < -34");

        Console.WriteLine("****************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
        Console.WriteLine("****************************************************");

        double x;

        Console.Write("Введите значение X: ");
        x = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("****************************************************");
        Console.WriteLine("* Введенные данные:");
        Console.WriteLine("* X = " + x);

        Console.WriteLine("****************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:");
        Console.WriteLine("****************************************************");

        Console.WriteLine("* Y = " + ds.Calculate(x));

        Console.WriteLine("****************************************************");

        Console.ReadKey();
    }
}


