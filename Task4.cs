using System;

namespace KamustaMundoApp
{
    class Task4
    {
        static void Main(string[] args)
        {
            string continueChoice = "Y";

            // While loop to repeat the program until user presses 'N'
            while (continueChoice.ToUpper() == "Y")
            {
                // Display menu
                Console.WriteLine("Press any following key to perform an arithmetic");
                Console.WriteLine("operation:");
                Console.WriteLine("1 - Addition");
                Console.WriteLine("2 - Subtraction");
                Console.WriteLine("3 - Multiplication");
                Console.WriteLine("4 - Division");
                
                // Get user's operation choice
                string choice = Console.ReadLine();

                // Get two values from user
                Console.Write("Enter Value 1: ");
                double value1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Value 2: ");
                double value2 = Convert.ToDouble(Console.ReadLine());

                double result = 0;
                string operation = "";
                bool validChoice = true;

                // Switch-case to select operation based on user choice
                switch (choice)
                {
                    case "1":
                        result = Addition(value1, value2);
                        operation = "+";
                        break;
                    case "2":
                        result = Subtraction(value1, value2);
                        operation = "-";
                        break;
                    case "3":
                        result = Multiplication(value1, value2);
                        operation = "*";
                        break;
                    case "4":
                        if (value2 == 0)
                        {
                            Console.WriteLine("Error: Cannot divide by zero!");
                            validChoice = false;
                        }
                        else
                        {
                            result = Division(value1, value2);
                            operation = "/";
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please select 1-4.");
                        validChoice = false;
                        break;
                }

                // Display result in the specified format
                if (validChoice)
                {
                    Console.WriteLine($"{value1} {operation} {value2} = {result}");
                }

                // Ask if user wants to continue
                Console.Write("Do you want to continue again (Y/N)? ");
                continueChoice = Console.ReadLine();
                Console.WriteLine();
            }

            Console.WriteLine("Thank you for using the calculator!");
        }

        // Separate method for Addition
        static double Addition(double a, double b)
        {
            return a + b;
        }

        // Separate method for Subtraction
        static double Subtraction(double a, double b)
        {
            return a - b;
        }

        // Separate method for Multiplication
        static double Multiplication(double a, double b)
        {
            return a * b;
        }

        // Separate method for Division
        static double Division(double a, double b)
        {
            return a / b;
        }
    }
}
