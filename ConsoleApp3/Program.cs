using System;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace MyFirstProgram
{
    class Program
    {
        /*static void Main(string[] args)
        {
            Rabbit r = new Rabbit();
            r.Flee(); 
            Hawk hawk = new Hawk();
            hawk.Hunt(); 
            Fish fish = new Fish();
            fish.Flee();
            fish.Hunt();
        }*/
        static void Main(string[] args)
        {
            /*List<String> food = new List<String>();

            food.Add("pizza");
            food.Add("hamburger");
            food.Add("pasta");
            food.Add("sushi");
            //food.Sort();
            //food.Reverse(); 
            //food.Clear();
            //food.Insert(0, "sushi");
            //Console.WriteLine(food.Count);
            String[] foodArray = food.ToArray(); 
            foreach (String item in foodArray)
            {
                Console.WriteLine(item);
            }
            //Console.WriteLine(food[1]);
            //Console.WriteLine(food.IndexOf("pizza"));
            //food.Remove("pizza");
            //Console.WriteLine (food.LastIndexOf("sushi")); 
            //Console.WriteLine(food.Contains("pizza")); 

            */
            /*List<Player> players = new List<Player>();
            Player player1 = new Player("Chad");
            Player player2 = new Player("Steve");
            Player player3 = new Player("Karen");

            players.Add(player1); 
            players.Add(player2);
            players.Add(player3);
            players.Add(new Player("Antun")); 

            foreach (Player player in players){
                Console.WriteLine(player); 
            }*/

            /*Car car = new Car(400);
            car.Speed = 20; 
            Console.WriteLine(car.Speed);
            Console.ReadKey();*/
            /*Car car = new Car("Porsche"); 
            Console.WriteLine(car.Model);*/
            // + mu kaze da odma izvuce string
            /*Console.WriteLine(Planets.Mars + " is planet #" + (int)Planets.Mars);
            String name = PlanetRadius.Pluto.ToString();
            int radius = (int)PlanetRadius.Pluto;
            double volume = Volume(PlanetRadius.Mars); 
            Console.WriteLine("planet: " + name);
            Console.WriteLine("radius: " + radius); */
            int[] intArray = { 1, 2, 3 };
            double[] doubleArray = { 1.0, 2.0, 3.0 };
            String[] stringArray = { "1", "2", "3" };
            displayElements(doubleArray);
            displayElements(intArray);

            Console.ReadKey(); 
        }
        public static void displayElements<Thing>(Thing[] array)
        {
            foreach (Thing x in array)
            {

                Console.WriteLine(x);
            }


        }
        /*public static double Volume (PlanetRadius radius)
        {
            double volume = (4.0 / 3.0 * Math.PI * Math.Pow((int)radius, 3));
            return volume; 

        }*/
    }
   /* enum Planets
    {
        Mercury = 1, 
        Venus = 2, 
        Pluto = 3, 
        Mars = 4, 
        
    }

    enum PlanetRadius
    {
        Mercury = 4546, 
        Venus = 7423,
        Pluto = 234234, 
        Mars = 1212, 
    }*/


    /*class Car
    {
        /*private int speed;
        public Car (int speed)
        {
            Speed = speed; 
        }
        public int Speed
        {
            get { return speed; }
            set { 
                if (value > 500)
                {
                    speed = 500;
                }
                else
                {
                    speed = value; 
                }
            }
        }*/
        /*public String Model
        {
            get; set;
        }
        public Car(String model)
        {
            this.Model = model; 
        }*/
}
    /*class Player
    {
        public String username; 
        public Player(string username)
        {
            this.username = username;
        }
        public override string ToString()
        {
            return username;
        }
    }*/
    /*interface IPrey
    {
        void Flee();  
    }
    interface IPredator
    {
        void Hunt(); 
    }
    class Rabbit : IPrey
    {
        public void Flee()
        {
            Console.WriteLine("Rabbit runs away!"); 
        }
    }
    class Hawk : IPredator
    {
        public void Hunt() {
            Console.WriteLine("Hawk hunts!"); 
        }
    }
    class Fish : IPrey, IPredator
    {
        public void Flee()
        {
           Console.WriteLine("Fish swims away!");
        }
        public void Hunt()
        {
            Console.WriteLine("Fish attacks!");
        }
    }*/
    

