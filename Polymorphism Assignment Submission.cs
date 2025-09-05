using System;

namespace PolymorphismAssignment
{
    // Step 1: Create an interface called IQuitable with a Quit() method
    public interface IQuitable
    {
        void Quit(); // Any class that implements this interface must define Quit()
    }

    // Step 2: Employee class inherits from IQuitable
    public class Employee : IQuitable
    {
        public string FirstName { get; set; } // Employee's first name
        public string LastName { get; set; }  // Employee's last name

        // Constructor to assign values when creating a new Employee object
        public Employee(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        // Step 2: Implement the Quit() method from IQuitable
        public void Quit()
        {
            Console.WriteLine($"{FirstName} {LastName} has quit the company.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Step 3: Use polymorphism
            // Create an Employee object, but reference it as type IQuitable
            IQuitable quitter = new Employee("Sbeih", "Sbeih");

            // Step 3: Call the Quit() method using the interface reference
            quitter.Quit();

            // Pause the console so output can be seen before it closes
            Console.ReadLine();
        }
    }
}