
using System;

// Abstract class
abstract class Person
{
    protected string name;
    protected int age;

    // Base class constructor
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
    string subject;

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
        Teacher t1 = new Teacher("Subham", 29, "Dot Net Technology");

        // Display details
        t1.Display();

        Console.ReadLine();
    }
}