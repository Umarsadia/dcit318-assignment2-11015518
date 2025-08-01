using System;

namespace AssignmentApp
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n--- DCIT 318 Assignment 2 ---");
                Console.WriteLine("1. Inheritance and Method Overriding");
                Console.WriteLine("2. Abstract Classes and Methods");
                Console.WriteLine("3. Interfaces");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        InheritanceDemo.Run();
                        break;
                    case "2":
                        AbstractClassDemo.Run();
                        break;
                    case "3":
                        InterfaceDemo.Run();
                        break;
                    case "4":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }
    }
}
