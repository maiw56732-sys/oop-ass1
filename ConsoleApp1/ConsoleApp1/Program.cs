using System;

enum WeekDays { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

class Program
{
    static void Main()
    {
        foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
            Console.WriteLine(day);
    }
}
