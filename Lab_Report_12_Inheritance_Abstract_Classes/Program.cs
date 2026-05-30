using System;

namespace LabReport12
{
    // Abstract class
    abstract class Person
    {
        // Data members
        public string name;
        public int age;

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
        public string subject;

        // Constructor using base keyword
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
            // Creating object of derived class
            Teacher t1 = new Teacher("Suman", 25, "Computer Science");

            // Display details
            t1.Display();

            Console.WriteLine("\nEnd of Program");
        }
    }
}