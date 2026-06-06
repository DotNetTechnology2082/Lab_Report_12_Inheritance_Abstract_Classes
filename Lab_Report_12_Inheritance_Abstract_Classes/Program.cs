using System;

// Abstract Class
abstract class Person
{
    protected string name;
    protected int age;

    // Base Class Constructor
    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }

    // Abstract Method
    public abstract void Display();
}

// Derived Class
class Teacher : Person
{
    private string subject;

    public Teacher(string name, int age, string subject) : base(name, age)
    {
        this.subject = subject;
    }

    // Implementing Abstract Method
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
        Teacher t1 = new Teacher("Rahul", 21, "Dotnet");

        t1.Display();

        Console.ReadLine();
    }
}