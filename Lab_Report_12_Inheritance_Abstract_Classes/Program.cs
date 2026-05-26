using System;

// Abstract class
abstract class Person
{
    // Data members
    protected string name;
    protected int age;

    // Constructor
    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }

    // Abstract method
    public abstract void Display();
}

// Derived class
class Teacher : Person
{
    private string subject;

    // Using base keyword
    public Teacher(string name, int age, string subject)
        : base(name, age)
    {
        this.subject = subject;
    }

    // Implementing abstract method
    public override void Display()
    {
        Console.WriteLine("Teacher Name: " + name);
        Console.WriteLine("Teacher Age: " + age);
        Console.WriteLine("Subject: " + subject);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Creating object
        Teacher t1 = new Teacher("Swastika", 21, "Computer Science");

        // Display details
        t1.Display();

        Console.ReadLine();
    }
}