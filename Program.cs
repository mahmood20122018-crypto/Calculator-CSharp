using System;
using System.Linq;

namespace Learn_C_.Calculator
{
    internal class Program
    {
        private static string Calc(string input, int where, int operation)
        {
            // operation 1 = multiply, 2 = divide, 3 = add, 4 = subtract
            int pos = 0;

            int num1 = 0;
            int num2 = 0;
            for (int x = where - 1; x >= 0; x--)
            {
                if (char.IsDigit(input[x]))
                {
                    if ((pos) != 0)
                    {
                        int result = (input[x] - '0') * (int)Math.Pow(10, pos) + num1;
                        num1 = result;
                        pos++;
                    }
                    else
                    {
                        int result = (input[x] - '0');
                        num1 = result;
                        pos++;
                    }
                }
                else
                {
                    break;
                }
            }
            pos = 0;
            for (int x = where + 1; x < input.Length; x++)
            {
                if (char.IsDigit(input[x]))
                {
                    if ((pos) != 0)
                    {
                        int result = num2 * (int)Math.Pow(10, pos) + (input[x] - '0');
                        num2 = result;
                        pos++;
                    }
                    else
                    {
                        int result = (input[x] - '0');
                        num2 = result;
                        pos++;
                    }
                }
                else
                {
                    break;
                }
            }
            int answer = 0;
            string replace = "";

            if (operation == 1)
            {
                answer = num1 * num2;
                replace = num1 + "*" + num2;
            }
            else if (operation == 2)
            {
                if (num2 == 0)
                {
                    Console.WriteLine("Cannot Divide by Zero");
                    throw new DivideByZeroException();
                }
                answer = num1 / num2;
                replace = num1 + "/" + num2;
            }
            else if (operation == 3)
            {
                answer = num1 + num2;
                replace = num1 + "+" + num2;
            }
            else if (operation == 4)
            {
                answer = num1 - num2;
                replace = num1 + "-" + num2;
            }
            input = input.Replace(replace, answer.ToString());
            return input;
        }

        private static void ScanMultiplicativeOperators(string input)
        {
            bool calculated = false;
            bool shouldContinue = false;
            string newInput = input;
            for (int x = 0; x < input.Length; x++)
            {
                char c = input[x];
                if (c.Equals('/'))
                {
                    try
                    {
                        newInput = Calc(input, x, 2);
                        calculated = true;
                    }
                    catch (DivideByZeroException)
                    {
                        Console.WriteLine("Cannot Divide by Zero");
                        return;
                    }
                }
                else if (c.Equals('*'))
                {
                    newInput = Calc(input, x, 1);
                    calculated = true;
                }

                if (calculated)
                {
                    foreach (char c2 in newInput)
                    {
                        if (!char.IsDigit(c2))
                        {
                            shouldContinue = true;
                        }
                    }
                    if (shouldContinue)
                    {
                        if (newInput.Contains('/') || newInput.Contains('*'))
                        {
                            Console.WriteLine(newInput);
                            ScanMultiplicativeOperators(newInput);
                            break;
                        }
                        else if (newInput.Contains('+') || newInput.Contains('-'))
                        {
                            Console.WriteLine(newInput);
                            ScanAdditiveOperators(newInput);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Final Answer: " + newInput);
                            break;
                        }
                    }
                }
            }
        }
        private static void ScanAdditiveOperators(string input)
        {
            bool calculated = false;
            bool shouldContinue = false;
            string newInput = input;
            for (int x = 0; x < input.Length; x++)
            {
                char c = input[x];
                if (c.Equals('+'))
                {
                    newInput = Calc(input, x, 3);
                    calculated = true;
                }
                else if (c.Equals('-'))
                {
                    newInput = Calc(input, x, 4);
                    calculated = true;
                }

                if (calculated)
                {
                    foreach (char c2 in newInput)
                    {
                        if (!char.IsDigit(c2))
                        {
                            shouldContinue = true;
                        }
                    }
                    if (shouldContinue)
                    {
                        Console.WriteLine(newInput);
                        ScanAdditiveOperators(newInput);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Final Answer: " + newInput);
                        break;
                    }
                }
            }
        }
        public static void Main(string[] args)
        {
            bool reAsk = true;
            while (reAsk)
            {
                reAsk = false;
                Console.WriteLine("What Would you like to Calculate?");
                string input = Console.ReadLine();
                foreach (char c in input)
                {
                    if (char.IsDigit(c) || (c == '+' || c == '-' || c == '*' || c == '/'))
                    {
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Input");
                        reAsk = true;
                        break;
                    }
                }
                if (reAsk == false)
                    ScanMultiplicativeOperators(input);
            }
        }
    }
}
