using System;

// Abstract Class
abstract class Person
{
    public string name;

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
    public string subject;

    // Constructor using base keyword
    public Teacher(string name, string subject) : base(name)
    {
        this.subject = subject;
    }

    // Implement abstract method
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
        Teacher t1 = new Teacher("Pradip", "Digital Marketing");
        t1.Display();

        Console.ReadLine();
    }
}