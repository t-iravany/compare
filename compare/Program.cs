using System;

namespace Compare
{
    class Compare
    {
        static void Main(string[] args)
        {
            Console.Write("Enter how many numbers you want to compare: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int count))
            {
                
                int[] numbers = new int[count];

                for (int i = 0; i < count; i++)
                {
                    Console.Write($"Enter number {i + 1}: ");
                    string? value = Console.ReadLine();

                    if (int.TryParse(value, out int num))
                    {
                        numbers[i] = num;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input! please enter a number!");
                        i--; 
                    }
                }

                int max = numbers[0];

                for (int i = 1; i < count; i++)
                {
                    if (numbers[i] > max)
                    {
                        max = numbers[i];
                    }
                }

                Console.WriteLine($"The largest number is: {max}");
            }
            else
            {
                Console.WriteLine("Please enter a valid number for count!");
            }

            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
