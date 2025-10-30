using System;

class Program
{
    static void Main(string[] args)
    {
        // Ask the user for their name
        Console.Write("Enter your name: ");


        // Read the user's input from the console
        string name = Console.ReadLine();


        // Greet the user with their name
        Console.WriteLine("Hello " + name);

        // Ask the user for their age
        Console.Write("Enter your age: ");


        // Read the user's input from the console
        int age = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Your age is " + age);
    }
}
