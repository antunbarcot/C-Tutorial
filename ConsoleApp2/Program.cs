using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics;
using System.Reflection;
//za one koje nisu static rade se objekti
namespace MyFirstProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            /*Car car1 = new Car("Mustang", "red");
            //ChangeColor(car1, "silver"); 
            Car car2 = Copy(car1);
            Console.WriteLine(car1.color + " " +  car1.model);
            Console.WriteLine(car2.color + " " + car2.model);*/
            /*Dog dog = new Dog();
            Cat cat = new Cat();

            dog.Speak();
            cat.Speak(); */
            /*Car car = new Car("Citroen", "C3", 2006, "black");
            Console.WriteLine(car.ToString());
            Console.ReadKey();*/
            Car car = new Car();
            Bicycle bicycle = new Bicycle();
            Boat boat = new Boat(); 


            Vehicle[] vehicles = {car, bicycle, boat};
            foreach (Vehicle x in vehicles) {
                x.go(); 
            }
        }
        /*public static void ChangeColor (Car car, String color)
        {
            car.color = color; 
        }*/
        /*public static Car Copy(Car car)
        {
            return new Car(car.color, car.model);
        }*/
    }
}
class Vehicle
{
    public virtual void go() { 
    }

}
class Car: Vehicle
{
    public override void go()
    {
        Console.WriteLine("The car is moving!"); 
    }

}
class Bicycle : Vehicle
{
    public override void go()
    {
        Console.WriteLine("The bicycle is moving!");
    }

}
class Boat : Vehicle
{
    public override void go()
    {
        Console.WriteLine("The boat is moving!");
    }
}
/*class Car
{
    String make;
    String model;
    int year;
    String color; 

    public Car (String make, String model, int year, String color)
    {
        this.make = make;   
        this.model = model;
        this.year = year;
        this.color = color;
    }
    public override string ToString()
    {
        String message = "This is a " + make + " " + model;
        return message;
    }
}*/
/*class Animal
{
    public virtual void Speak()
    {
        Console.WriteLine("The animal goes brr"); 
    }
}
class Dog : Animal
{
    public override void Speak()
    {
        Console.WriteLine("The dog goes woof"); 
    }

}
class Cat : Animal
{
    public override void Speak()
    {
        Console.WriteLine("The cat goes mjau");
    }
}*/
/*class Car
{
    public String model;
    public String color; 
    public Car (String model, String color)
    { 
        this.model = model;
        this.color = color;
    }
}*/
