using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            /*Messages.Hello();
            Messages.Waiting();
            Messages.Bye();*/

            /*Human human1 = new Human("Kozic", 20);
            human1.age = 39; 
            human1.Eat();
            human1.Sleep();

            Console.WriteLine($"This is {human1.name}, he is {human1.age} years old."); 
            Console.ReadKey(); */
            /*Car car1 = new Car("Mustang");
            Car car2 = new Car("Corvette");

            Console.WriteLine(Car.number);
            Car.StartRace(); */

            //Pizza pizza = new Pizza("stuffed crust", "red", "mozzarella"); 

            /*Car car = new Car(); 
            Bike bike = new Bike();
            Boat boat = new Boat();*/

            Car[]garage = new Car[3];  

            Car car1 = new Car("Mustang");
            Car car2 = new Car("Corvette");
            Car car3 = new Car("Lambo");

            garage[0] = car1; 
            garage[1] = car2;
            garage[2] = car3;

            Car[]garage2 = { new Car("Mustang"), new Car("Corvette"), new Car("Lambo") };


            foreach (Car car in garage)
            {
                Console.WriteLine(car.model); 
            }
            Console.WriteLine("");

            foreach (Car car in garage2) {
                Console.WriteLine(car.model); 
            }


            Console.ReadKey();
        }
    }
    class Car
    {
        public String model; 
        public Car (String model)
        {
            this.model = model; 
        }
    }
    /*abstract class Vehicle
    {
        public int speed = 0;
        public void go()
        {
            Console.WriteLine("This vehicle is moving!");
        }
    }
    class Car : Vehicle
    {
        public int wheels = 4; 
        int maxspeed = 500;

    }
    class Bike : Vehicle
    {
        public int wheels = 2;
        int maxspeed = 50; 
    }
    class Boat : Vehicle
    {
        public int wheels = 0;
        int maxspeed = 100;
    }/*

    /*class Human
    {
        public String name;
        public int age;
        public Human (String ime, int god)
        {
            this.name = ime;
            this.age = god; 
        }
        public void Eat()
        {
            Console.WriteLine(name + " is eating");
        }
        public void Sleep()
        {
            Console.WriteLine(name + " is sleeping");
        }
    }*/
    /*class Car
    {
        String model;
        public static int number; 
        public Car (String model)
        {
            this.model = model;
            number++; 
        }
        public static void StartRace()
        {
            Console.WriteLine("The race has begun");
        }
    }*/

    /*class Pizza
    {
        String bread;
        String sauce;
        String cheese;
        String topping; 

        public Pizza (String bread, String sauce, String cheese, String topping)
        {
            this.bread = bread; 
            this.sauce = sauce;
            this.cheese = cheese;
            this.topping = topping;
        }
        public Pizza (String bread, String sauce, String cheese)
        {
            this.bread = bread;
            this.sauce = sauce;
            this.cheese = cheese;
        }
    }*/

}

