using System;

class Program
{
    static void Main()
    {
        var date = new DateLib.Date(28, 2, 2028);
        Console.WriteLine(date + " -> " + date.AddDay());
    }
}
