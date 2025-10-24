using System;

enum Season { Spring, Summer, Autumn, Winter }

class Program
{
    static void Main()
    {
        Console.Write("Enter season name: ");
        string input = Console.ReadLine()!;
        if (Enum.TryParse(input, true, out Season s))
        {
            switch (s)
            {
                case Season.Spring: Console.WriteLine("March to May"); break;
                case Season.Summer: Console.WriteLine("June to August"); break;
                case Season.Autumn: Console.WriteLine("September to November"); break;
                case Season.Winter: Console.WriteLine("December to February"); break;
            }
        }
        else Console.WriteLine("Invalid season");
    }
}
