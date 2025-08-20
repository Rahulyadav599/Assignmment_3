using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    partial class Person
    {
        public void PrintFullName()
        {
            Console.WriteLine(FirstName + " " + LastName);
        }
    }

    partial class Employee2
    {
        public int CalculateSalary()
        {
            return Salary + Bonus;
        }
    }

    internal class Part2
    {
    }
}
