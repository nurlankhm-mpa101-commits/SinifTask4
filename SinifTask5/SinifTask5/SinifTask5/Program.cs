using System;

namespace EnumCastingExample
{
    enum ColorType
    {
        Red = 1,
        Green = 2,
        Blue = 3,
        Yellow = 4
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter color code ----- 1-4 ----- : ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int colorCode))
            {

                if (colorCode >= 1 && colorCode <= 4)
                {

                    ColorType selectedColor = (ColorType)colorCode;
                    Console.WriteLine($"Selected color: {selectedColor}");
                }
                else
                {
                    Console.WriteLine("Invalid color code");
                }
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a number between 1 and 4.");
            }
        }
    }
}
