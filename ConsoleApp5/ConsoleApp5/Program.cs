using System;

enum Colors { Red, Green, Blue }

class Program
{
    static void Main()
    {
        Console.Write("Enter color name: ");
        string input = Console.ReadLine()!;
        if (Enum.TryParse(input, true, out Colors c))
            Console.WriteLine($"{c} is a primary color");
        else
            Console.WriteLine("Not a primary color");
    }
}
