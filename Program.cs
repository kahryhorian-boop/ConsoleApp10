using System;

class Program
{
    // універсальний делегат Func<T,T,T>
    static double Add(double a, double b) => a + b;
    static double Sub(double a, double b) => a - b;
    static double Mul(double a, double b) => a * b;
    static double Div(double a, double b) => b != 0 ? a / b : double.NaN;

    static void Main()
    {
        Console.Write("Введіть перше число: ");
        double x = double.Parse(Console.ReadLine());

        Console.Write("Введіть друге число: ");
        double y = double.Parse(Console.ReadLine());

        Console.Write("Оберіть операцію (+,-,*,/): ");
        char op = Console.ReadKey().KeyChar;
        Console.WriteLine();

        Func<double, double, double> operation = null;

        switch (op)
        {
            case '+': operation = Add; break;
            case '-': operation = Sub; break;
            case '*': operation = Mul; break;
            case '/': operation = Div; break;
            default:
                Console.WriteLine("Невідома операція!");
                return;
        }

        double result = operation(x, y);

        Console.WriteLine($"Результат: {result}");
    }
}

