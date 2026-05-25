using System;

// Abstract Base Class
abstract class Person
{
    protected string name;

    // Constructor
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

    // Using base keyword
    public Teacher(string name, string subject) : base(name)
    {
        this.subject = subject;
    }

    // Implementing abstract method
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
        Teacher t = new Teacher("Annie", "General Knowledge");

        t.Display();

        Console.ReadLine();
    }
}

