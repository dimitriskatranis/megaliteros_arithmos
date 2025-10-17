using System;
class Prog
{
    public static void Main()
    {
        int a, b;
        Console.WriteLine("Bale tous dio arithmous:");
        a = Convert.ToInt32(Console.ReadLine());
        b = Convert.ToInt32(Console.ReadLine());
        if (a>b)
        {
            Console.WriteLine("O protos arithmos einai o megalyteros ( {0} )", a);
        }
        else if (a==b)
        {
            Console.WriteLine(" Oi dio arithmoi einai isoi");
        }
        else
        {
            Console.WriteLine("O deuteros arithmos einai o megaliteros  ( {0} )", b);
        }
        Console.ReadLine();
    }
}