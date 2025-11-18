using System;
using System.ComponentModel.Design;
class Program
{
    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("Enter the First Number");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter the Second Number");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter operations (+ , - , / , *) : ");
            string? op = Console.ReadLine();

            double result = 0;

            if (op == "+")
            {
                result = num1 + num2;
            }
            else if (op == "-")
            {
                result = num1 - num2;
            }
            else if (op == "*")
            {
                result = num1 * num2;

            }
            else if (op == "/")
            {
                result = num1 / num2;

            }
            else
            {
                Console.WriteLine("Cannot divide by zero");
            }

            Console.WriteLine($"Result: {result}");
            Console.WriteLine("do You want to continous this? (yes/no)");
            string choice = Console.ReadLine().ToLower();
            if (choice != "yes")
            {
                break;
            }

        }
        Console.WriteLine("Calculation Close");

    }
}