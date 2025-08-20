using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Assignment_3
{
    class Employee
    {
        public string Name;
        public int Age;
        public int Salary;

        public void display()
        {
            Console.WriteLine("Name: " + Name + ", Age: " + Age + ", Salary: " + Salary);
        }
    }

    class BankAccount
    {
        public string AccountNo, AccountHolderName;
        public int Balance;

        public void deposit(int amount)
        {
            Balance += amount;
            Console.WriteLine("Deposited: " + amount + ", New Balance: " + Balance);
        }

        public void withdraw(int amount)
        {
            if(amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine("Withdrawn: " + amount + ", Remaining Balance: " + Balance);
            }else
            {
                Console.WriteLine("Out of Balance");
            }
        }

        public void display()
        {
            Console.WriteLine("Account Number: " + AccountNo + ", Holder: " + AccountHolderName + ", Balance: " + Balance);
        }
    }

    static class MathHelper
    {
        public static double CalculateAverage(int[] num)
        {
            if (num.Length == 0) return 0;
            return num.Average();
        }
    }

    static class Logger
    {
        public static void LogMessage(string message)
        {
            Console.WriteLine(message);
        }
    }

    partial class Person
    {
        public string FirstName;
        public string LastName;
    }


    partial class Employee2
    {
        public string Name;
        public int Salary;
        public int Bonus;
    }

    abstract class Shape
    {
        public abstract double Area();
    }

    class Circle : Shape
    {
        public double radius;
        public override double  Area()
        {
            return 3.14 * radius * radius;
        }
    }

    class Ractangle: Shape
    {
        public double width;
        public double height;

        public override double Area()
        {
            return width * height;
        }
    }

    abstract class Animal
    {
        public string Name;
        public int Age;
        public abstract void speak();
    }

    class Dog: Animal
    {
        public override void speak()
        {
            Console.WriteLine(Name + " says: I am Dog");
        }
    }


    class Cat : Animal
    {
        public override void speak()
        {
            Console.WriteLine(Name + " says: Meow!");
        }
    }

    class Vehicle
    {
        public void StartEngine()
        {
            Console.WriteLine("Engine started.");
        }
        public void StopEngine()
        {
            Console.WriteLine("Engine stopped.");
        }
    }

    sealed class Car : Vehicle
    {
        public void Drive()
        {
            Console.WriteLine("Car is driving.");
        }
    }
    class BankAccount2
    {
        public string AccountNumber;
        public double Balance;
    }

    sealed class SavingsAccount : BankAccount2
    {
        public double InterestRate;
        public void CalculateInterest()
        {
            double interest = Balance * InterestRate / 100;
            Console.WriteLine("Interest: " + interest);
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            emp.Name = "Vijay";
            emp.Age = 20;
            emp.Salary = 50000;
            emp.display();



            BankAccount acc = new BankAccount();
            acc.AccountNo= "12345";
            acc.AccountHolderName = "Vijay";
            acc.deposit(1000);
            acc.withdraw(500);
            acc.display();

            int[] nums = { 10, 20, 30 };
            Console.WriteLine("Average: " + MathHelper.CalculateAverage(nums));

            Logger.LogMessage("This is a test log.");

            Person p = new Person();
            p.FirstName = "Vijay";
            p.LastName = "Singh";
            p.PrintFullName();

            Employee2 e2 = new Employee2();
            e2.Name = "Vijay";
            e2.Salary = 40000;
            e2.Bonus = 5000;
            Console.WriteLine("Total Salary: " + e2.CalculateSalary());

            Circle c = new Circle();
            c.radius = 5;
            Ractangle r = new Ractangle();
            r.width = 4;
            r.height = 6;
            Console.WriteLine("Circle Area: " + c.Area());
            Console.WriteLine("Rectangle Area: " + r.Area());



            Dog d = new Dog();
            d.Name = "Tommy";
            d.Age = 3;
            Cat cat = new Cat();
            cat.Name = "Kitty";
            cat.Age = 2;
            d.speak();
            cat.speak();


            Car car = new Car();
            car.StartEngine();
            car.Drive();
            car.StopEngine();



            SavingsAccount sa = new SavingsAccount();
            sa.AccountNumber = "98765";
            sa.Balance = 10000;
            sa.InterestRate = 5;
            sa.CalculateInterest();

            Console.ReadLine();
        }
    }
}
