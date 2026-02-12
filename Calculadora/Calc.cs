using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator {
    internal class Calc {
        static public void Main() {
            int[] numbers = new int[2];

            for (int i = 0; i < 2; i++) {

                while (true) {

                    Console.WriteLine($"Enter a two numbers for a calculator: Number {i + 1}");
                    string input = Console.ReadLine();

                    if (!int.TryParse(input, out int number) || number < 0) {
                        Console.WriteLine("ERROR: Numbers negative not accept");
                    } else {
                        numbers[i] = number;
                        break;
                    }
                }
            }

            Console.WriteLine("\n Choose an operations");
            Console.WriteLine("1 - Sum");
            Console.WriteLine("2 - Subtraction");
            Console.WriteLine("3 - Multiply");
            Console.WriteLine("4 - Division");

            Console.Write("Option: ");
            int option = int.Parse(Console.ReadLine());

            int result = 0;


            switch (option) {
                case 1:
                    result = numbers[0] + numbers[1];
                    Console.WriteLine($"Result of Sum: {result}");
                    break;

                case 2:
                    result = numbers[0] - numbers[1];
                    Console.WriteLine($"Result of Subtraction: {result}");
                    break;

                case 3:
                    result = numbers[0] * numbers[1];
                    Console.WriteLine($"Result of Multiply : {result}");
                    break;

                case 4:
                    if (numbers[1] == 0) {
                        Console.WriteLine("ERROR: Division by zero");
                    } else {

                        result = numbers[0] / numbers[1];
                        Console.WriteLine($"Result of division: {result}");
                    }
                    break;

                default:
                    Console.WriteLine("Option Invalid");
                    break;
            }



        }
    }
}
