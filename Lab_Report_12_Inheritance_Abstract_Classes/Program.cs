using System;

// Abstract Class
abstract class Person
{
    protected string name;

    // Base Class Constructor
    public Person(string name)
    {
        this.name = name;
    }

    // Abstract Method
    public abstract void Display();
}

// Derived Class
class Teacher : Person
{
    private string subject;

    public Teacher(string name, string subject) : base(name)
    {
        this.subject = subject;
    }

    // Implementing Abstract Method
    public override void Display()
    {
        Console.WriteLine("Teacher Name: " + name);
        Console.WriteLine("Subject: " + subject);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Teacher t1 = new Teacher("Namrata", "Computer Science");

        t1.Display();

        Console.ReadLine();
    }
}