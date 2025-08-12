using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Rectangle Area Calculator");

        int length = ReadInt("Enter length (int): ");
        float width = ReadFloat("Enter width (float): ");
        double height = ReadDouble("Enter height (double): ");

        int areaInt = length * (int)width;
        float areaFloat = length * width;
        double areaDouble = length * height;

        Console.WriteLine($"Area (int calculation): {areaInt}");
        Console.WriteLine($"Area (float calculation): {areaFloat}");
        Console.WriteLine($"Area (double calculation): {areaDouble}");
    }

    static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        return int.Parse(Console.ReadLine());
    }

    static float ReadFloat(string prompt)
    {
        Console.Write(prompt);
        return float.Parse(Console.ReadLine());
    }

    static double ReadDouble(string prompt)
    {
        Console.Write(prompt);
        return double.Parse(Console.ReadLine());
    }
}
