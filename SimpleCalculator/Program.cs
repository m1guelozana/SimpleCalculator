using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Simple Calculator");

        bool shallExit = false;

        void PrintFinalEquation(double num1, double num2, double result, string operation)
        {
            Console.WriteLine($"{num1} {operation} {num2} = {result}");
        }

        bool ExitCaseSensitive(string left, string right)
        {
            return left.ToUpper() == right.ToUpper();
        }

        while (!shallExit)
        {
            Console.WriteLine("Enter first number: ");
            var firstInput = Console.ReadLine();
            var num1 = double.Parse(firstInput);

            Console.WriteLine("Enter second number: ");
            var secondInput = Console.ReadLine();
            var num2 = double.Parse(secondInput);

            Console.WriteLine("Select an operation: ");
            Console.WriteLine("[+] sum numbers");
            Console.WriteLine("[-] subtract numbers");
            Console.WriteLine("[*] multiply numbers");
            Console.WriteLine("[/] divide numbers");
            Console.WriteLine("[E]xit");
            var operation = Console.ReadLine();

            if (operation == "+")
            {
                var sum = num1 + num2;
                PrintFinalEquation(num1, num2, sum, "+");
            }
            else if (operation == "-")
            {
                var sub = num1 - num2;
                PrintFinalEquation(num1, num2, sub, "-");
            }
            else if (operation == "*")
            {
                var multiply = num1 * num2;
                PrintFinalEquation(num1, num2, multiply, "*");
            }
            else if (operation == "/")
            {
                if (num2 == 0)
                {
                    Console.WriteLine("Cannot divide by zero!");
                }
                else
                {
                    var divide = num1 / num2;
                    PrintFinalEquation(num1, num2, divide, "/");
                }
            }
            else if (ExitCaseSensitive(operation, "E"))
            {
                Console.WriteLine("Exiting...");
                shallExit = true;
            }
            else
            {
                Console.WriteLine("Enter a valid operation");
            }
        }
    }
}
