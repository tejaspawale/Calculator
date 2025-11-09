using System;

namespace Calaculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World");

            Console.ReadKey();

            Console.WriteLine("Please enter first your first number:");
            int num1;

            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("You entered: " + num1);
            Console.WriteLine("Please enter your second number:");
            int num2;

            num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("You entered: " + num2);

            Console.WriteLine("Please Enter for addtion +,for subtraction -,for Multiplication *,for Division /");
            string op;
            op = Console.ReadLine();
            Console.WriteLine("You entered: " + op);

            if (op == "+")
            {
                Console.WriteLine("The result is: " + (num1 + num2));
            }
            else if (op == "-")
            {
                Console.WriteLine("The result is: " + (num1 - num2));
            }
            else if (op == "*")
            {
                Console.WriteLine("The result is: " + (num1 * num2));
            }
            else if (op == "/")
            {
                Console.WriteLine("The result is: " + (num1 / num2));
            }
            else
            {
                Console.WriteLine("Invalid operator");
            }
        }
    }
}