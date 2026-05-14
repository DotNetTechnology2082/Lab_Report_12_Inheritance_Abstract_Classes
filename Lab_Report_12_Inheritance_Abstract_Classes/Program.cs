using System;

// Abstract class
abstract class Person
{
    protected string name;
    protected int age;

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

    public Teacher(string name, int age, string subject)
        : base(name, age)   // Using base keyword
    {
        this.subject = subject;
    }

    // Implementing abstract method
    public override void Display()
    {
        Console.WriteLine("Teacher Details");
        Console.WriteLine("Name    : " + name);
        Console.WriteLine("Age     : " + age);
        Console.WriteLine("Subject : " + subject);
    }
}

class Program
{
    static void Main()
    {
        Teacher t = new Teacher("Suvam Basnet", 21, "Computer Science");
        t.Display();
    }
}