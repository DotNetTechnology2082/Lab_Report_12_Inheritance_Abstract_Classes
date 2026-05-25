using System;

// Abstract class
abstract class Person
{
    public string name;
    public int age;

    // Constructor in abstract class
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
    public string subject;

    // Using base keyword to call parent constructor
    public Teacher(string name, int age, string subject)
        : base(name, age)
    {
        this.subject = subject;
    }

    // Implementing abstract method
    public override void Display()
    {
        Console.WriteLine("Teacher Details:");
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Subject: " + subject);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Teacher t1 = new Teacher("Tashi Sherpa", 20, "DotNet Technology");

        t1.Display();

        Console.ReadLine();
    }
}