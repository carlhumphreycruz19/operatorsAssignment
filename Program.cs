using System;

namespace EmployeeComparisonApp
{
    // Define an Employee class
    class Employee
    {
        // Property to store Employee ID
        public int Id { get; set; }

        // Property to store Employee First Name
        public string FirstName { get; set; }

        // Property to store Employee Last Name
        public string LastName { get; set; }

        // Overload the "==" operator to compare two Employee objects by their Id
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            // Check if both objects are null → return true
            if (ReferenceEquals(emp1, null) && ReferenceEquals(emp2, null))
                return true;

            // If one is null and the other is not → return false
            if (ReferenceEquals(emp1, null) || ReferenceEquals(emp2, null))
                return false;

            // Compare Ids of both employees
            return emp1.Id == emp2.Id;
        }

        // Overload the "!=" operator (must be done in pairs with "==")
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            // Reuse the "==" logic and invert the result
            return !(emp1 == emp2);
        }

        // Override Equals() method (best practice when overloading "==")
        public override bool Equals(object obj)
        {
            // Try to cast object to Employee
            var other = obj as Employee;

            // If cast fails → return false
            if (other == null) return false;

            // Compare by Id
            return this.Id == other.Id;
        }

        // Override GetHashCode() (required when overriding Equals)
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Instantiate first Employee object and assign values
            Employee emp1 = new Employee()
            {
                Id = 101,
                FirstName = "Alice",
                LastName = "Smith"
            };

            // Instantiate second Employee object and assign values
            Employee emp2 = new Employee()
            {
                Id = 101,  // same Id as emp1 for equality test
                FirstName = "Bob",
                LastName = "Johnson"
            };

            // Compare emp1 and emp2 using the overloaded "==" operator
            Console.WriteLine("Are emp1 and emp2 equal? " + (emp1 == emp2));

            // Compare emp1 and emp2 using the overloaded "!=" operator
            Console.WriteLine("Are emp1 and emp2 not equal? " + (emp1 != emp2));

            // Pause console so results remain visible
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}

