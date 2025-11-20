using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Security.Authentication;
//namespace EnumandRecordTask
//{ 
class Program
{
    //Task 1
    //static void Main(string[] args)
    //{
    //    // creating two objects of student
        Student s1 = new Student();
        Student s2 = new Student();

    //    s1.name = "Darshan";
    //    s1.age = 12;
    //    s1.rollno = 23;

    //    s2.name = "Amit";
    //    s2.age = 11;
    //    s2.rollno = 45;

    //    Console.WriteLine("Student 1: ");
    //    Console.WriteLine($"Name: {s1.name},Age:{s1.age},Roll:{s1.rollno}");

    //    Console.WriteLine("Student 2: ");
    //    Console.WriteLine($"Name: {s2.name},Age:{s2.age},Roll:{s2.rollno}");

    //    Console.WriteLine($"College Name: {Student.CollageName}");
    //}
    //Task 2
    //    static void Main(String[] args)
    //    {
    //        Calculator calc = new Calculator();

    //        calc.PrintWelcome();

    //        int sum = calc.Add(5, 10);
    //        Console.WriteLine($"Sum: {sum}");

    //        int product1 = calc.Multiply(4,5);
    //        Console.WriteLine($"Product1: {product1}");

    //        //Multiply with default parameter
    //        int product2 = calc.Multiply(4);
    //        Console.WriteLine($"Product2: {product2}");

    //    }
    //}

    //Task 3 
    //static void Main(string[] args)
    //{
    //    //Create objects of parameter demo class
    //    ParameterDemo demo = new ParameterDemo();
    //    //Ref parameter demo
    //    int value = 10;
    //    demo.Increase(ref value);
    //    Console.WriteLine($"Increased Value: {value}");
    //    //Out parameter demo
    //    demo.GetFullName(out string fullName);
    //    Console.WriteLine($"Full Name: {fullName}");
    //    //Params parameter demo
    //    int result = demo.SumAll(1, 2, 3, 4, 5);
    //    Console.WriteLine($"Sum of all numbers: {result}");
    //}

    //Task 4
    //    static void Main(string[] args)
    //    {
    //       Player p1 = new Player();
    //        Console.WriteLine($"Player 1- Name: {p1.playerName}, Level: {p1.level}, Health: {p1.health}");

    //        // Object using parameterized constructor
    //        Player p2 = new Player("Darshan", 5, 100);
    //        Console.WriteLine($"Player 2 - Name: {p2.playerName}, Level: {p2.level}, Health: {p2.health}");
    //}

    //Task 5
    //    static void Main(string[] args)
    //    {
    //        Console.WriteLine("Enter the day");
    //        string dayInput = Console.ReadLine().Trim().ToLower();

    //        if (dayInput == "friday" || dayInput == "saturday")
    //        {
    //            Console.WriteLine("It is Weekend");
    //        }
    //        else
    //        {
    //            Console.WriteLine("It is a Weekday");
    //        }
    //        // Create first Book object
    //        Book book1 = new Book("Atomic Habits", "James Clear", 1200);

    //        // Create second Book using 'with'
    //        Book book2 = book1 with { Title = "The Alchemist", Price = 999 };

    //        // Print first object
    //        Console.WriteLine("\nFirst Book Object:");
    //        Console.WriteLine(book1);

    //        // Deconstruct second book
    //        var (title, author, price) = book2;

    //        Console.WriteLine("\nDeconstructed Second Book:");
    //        Console.WriteLine($"Title: {title}");
    //        Console.WriteLine($"Author: {author}");
    //        Console.WriteLine($"Price: {price}");
    //    }
    //}
    //}
    //public enum Daytype
    //{
    //    weekday,
    //    Weekend
    //}

    //public record Book(string Title, string Author, double Price);

    //Task 6
//    static void Main(string[] args)
//    {
//        Console.Write("Enter marks: ");
//        int.TryParse(Console.ReadLine(), out int marks);

//        Console.Write("Enter total: ");
//        int.TryParse(Console.ReadLine(), out int total);

//        if (total == 0)
//        {
//            Console.WriteLine("Total cannot be zero!");
//            return;
//        }

//        //FIXED: convert to double to avoid integer division
//        double percentage = ((double)marks / total) * 100;

//        Console.WriteLine($"Percentage: {percentage}");
//   }
//}

