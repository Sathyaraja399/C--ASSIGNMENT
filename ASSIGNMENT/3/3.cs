using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your gender (M/F): ");
        char gender = Convert.ToChar(Console.ReadLine());

        if (gender == 'M')
        {
            Console.WriteLine("Male");
        }
        else if (gender == 'F')
        {
            Console.WriteLine("Female");
        }
        else
        {
            Console.WriteLine("Other");
        }
    }
}