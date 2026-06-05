using System;
using System.ComponentModel.Design;
using System.Numerics;
using System.Runtime.CompilerServices;
namespace MyFirstProgram
{
    class Program
    {
        static void Main(string[] args)

        {
            /*int x;
            x = 12;
            int y = 321;
            char symbol = '@'; 
            Console.WriteLine(x); Console.WriteLine(y);
            int age = 21;
            double height = 3000.5;
            String name = "Bro"; 
            Console.WriteLine("Your age is " + age);
            Console.WriteLine("Your age is " + height + "cm");
            Console.WriteLine("Your symbol is: "+symbol);
            Console.WriteLine("Hello " + name);*/

            /*const double pi = 3.14;
            Console.WriteLine(pi);
            Console.ReadKey(); */

            /*double a = 3.14; 
            int b = Convert.ToInt32(a);
            int c = 123; 
            double d = Convert.ToDouble(c);
            int e = 321;
            String f = Convert.ToString(e); 
            Console.WriteLine(d.GetType());
            Console.WriteLine(d);
            Console.WriteLine(f);

            String i = "true"; 
            bool j = Convert.ToBoolean(i);
            Console.WriteLine(j);*/

            /*Console.WriteLine("What is Your name?"); 
            String name = Console.ReadLine();
            Console.WriteLine("Hello " + name);
            Console.ReadKey();*/
            /*int friends = 5; 
            friends = friends + 1;
            Console.WriteLine(friends);
            int remainder = friends % 2;
            Console.WriteLine(remainder); */
            /*double x = 3.14;
            double a = Math.Pow(x, 2);
            double c = Math.Abs(x);
            double d = Math.Round(x);
            double f = Math.Ceiling(x); 

            Console.WriteLine(f); 

            Console.ReadKey(); */

            /*Random random = new Random();
            int x = random.Next(1,7) + 100;
            double num = random.NextDouble(); 
            Console.WriteLine(num);
            Console.ReadKey(); */
            /*Console.WriteLine("Enter side A: ");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter side B: "); 
            double b = Convert.ToDouble(Console.ReadLine());
            double c = Math.Sqrt((a * a) + (b * b));
            Console.WriteLine("The hypotenuse is: " + c); 
            Console.WriteLine("The hypotenuse is: " + c); */
            /*String fullName = "Bro Code";
            String phoneNumber = "123-456-7890";*/
            /*fullName = fullName.ToUpper();
            Console.WriteLine(fullName);*/
            //phoneNumber = phoneNumber.Replace("-", "/");
            //Console.WriteLine(phoneNumber);
            //String userName = fullName.Insert(0,"Mr.");
            /*String firstName = fullName.Substring(0, 3);
            Console.WriteLine(firstName.Length);
            Console.WriteLine(firstName);
            String lastName = fullName.Substring(4, 4);
            Console.WriteLine(lastName); */
            /*Console.WriteLine("Please enter your name: ");
            String name = Console.ReadLine();*/

            /* Console.WriteLine(name); 

             Console.ReadKey();*/
            /*Console.WriteLine("Unesi dan u tjednu: ");
            String day = Console.ReadLine();

            switch (day)
            {
                case "Monday":
                    Console.WriteLine("It's Monday!");
                    break;
                default:
                    Console.WriteLine(day + " is not a day");
                    break; 
            }
            Console.ReadKey();*/

            /*Console.WriteLine("What's the temperature?");
            double temp = Convert.ToDouble(Console.ReadLine()); 
            if (temp >= 10 && temp <= 25)
            {
                Console.WriteLine("It's warm outside"); 
            }
            else
            {
                Console.WriteLine("Ouch!"); 
            }*/
            /*Console.Write("Unesi svoje ime: ");
            String name = Console.ReadLine(); 
            while (name == "")
            {
                Console.Write("Enter your name: ");
                name = Console.ReadLine(); 
            }
            Console.WriteLine("Hello " + name);
            Console.ReadKey(); */

            /*Console.Write("How many rows?: ");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.Write("How many columns?: ");
            int columns = Convert.ToInt32(Console.ReadLine());

            Console.Write("What symbol: ");
            String symbol = Console.ReadLine(); 
            
            /*Console.WriteLine() automatski prelazi u drugi red*/
            /* for (int i = 0; i < rows; i++)
             {
                 for (int j = 0; j < columns; j++)
                 {
                     Console.Write(symbol); 
                 }
                 Console.WriteLine();
             }
             Console.ReadKey(); */

            /*Random random = new Random();
            bool playAgain = true;
            int min = 1;
            int max = 100;
            int guess;
            int number;
            int guesses;
            String response; 

            while (playAgain) {
                guess = 0;
                guesses = 0;
                response = ""; 
                number = random.Next(min, max + 1);
                while (guess != number)
                {
                    Console.WriteLine("Guess a number between " + min + " - " + max + " : ");
                    guess = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Guess: " + guess);

                    if (guess > number)
                    {
                        Console.WriteLine(guess + "is too high!");
                    }
                    else if (guess < number)
                    {
                        Console.WriteLine(guess + "is too low!");
                    }
                    guesses++;
                }
                Console.WriteLine("Number: " + number);
                Console.WriteLine("YOU WIN!!");
                Console.WriteLine("Guesses: " + guesses);
                Console.WriteLine("Hoces li opet? (Y/N)");
                response = Console.ReadLine();
                response = response.ToUpper();
                if (response == "Y")
                {
                    playAgain = true; 
                }
                else
                {
                    playAgain = false;
                }
            }
            Console.WriteLine("Thanks for playing! ... I guess");
            Console.ReadKey();  
        }
    }*/
            /*String[] cars= { "BMW", "Audi", "Mustang", "Corvette" };*/

            /*String[] cars = new string[3];

            cars[0] = "BMW";
            cars[1] = "Audi"; 
            cars[2] = "Mustang"; 


            for (int i = 0; i < cars.Length; i++)
            {
                Console.WriteLine(cars[i]); 
            }*/

            /*String[] cars = { "BMW", "Audi", "Mustang", "Corvette" };

            for (int i = 0; i < cars.Length; i+=2)
            {
                Console.WriteLine(cars[i]);
            }
            Console.WriteLine(""); 
            foreach (String car in cars)
            {
                Console.WriteLine(car); 

            }*/
            /*String name = "Antun B"; 
            singHappyBirthday(name); 
           */
            //double x;
            //double y;
            //double result;
            //Console.WriteLine("Enter in number 1: ");
            //x = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter in number 2: ");
            //y = Convert.ToDouble(Console.ReadLine());
            //result = Multiply(x, y);
            //Console.WriteLine(result);
            /*double ukupno;
            ukupno = Zbroji(3.99, 3.23, 4.87, 1.5, 67);
            Console.WriteLine(ukupno);*/
            //    double x, y;  
            //    double result; 
            //    try
            //    {
            //        Console.Write("Enter number 1: ");
            //        x = Convert.ToInt32(Console.ReadLine());
            //        Console.Write("Enter number 2: ");
            //        y = Convert.ToInt32(Console.ReadLine());

            //        result = x / y;
            //        Console.WriteLine("result: " + result); 
            //    }
            //    catch(FormatException d)
            //    {
            //        Console.WriteLine("Enter ONLY numbers PLEASE!"); 
            //    }
            //    catch(DivideByZeroException d)
            //    {
            //        Console.WriteLine("Not possible to divide by 0 IDIOT!");
            //    }
            //    catch (Exception d)
            //    {
            //        Console.WriteLine("Something happened!");
            //    }
            //    finally
            //    {
            //        Console.WriteLine("Hvala na suradnji!"); 
            //    }
            //    Console.ReadKey(); 
            //}
            /*static void singHappyBirthday(String x)
            {
                Console.WriteLine("Happy Birthday to " + x + "!!!!!!"); 
            }*/
            //static double Multiply(double x, double y)
            //{
            //    double z = x * y;
            //    return z; 
            //} 
            //sa params ne triba znati broj argumenata 
            /* static double Zbroji(params double[] cijene)
             {
                 double ukupno = 0; 
                 foreach (double x in cijene)
                 {
                     ukupno += x;
                 }
                 return ukupno; 
             } */
            /*double temp = 20;
            String message = (temp > 15) ? ("Toplo") : ("Hladno");
            Console.WriteLine(message);
            Console.WriteLine((temp > 15) ? ("Toplo") : ("Hladno")); */

            /*String firstName = "Bro";
            String lastName = "Code";
            int age = 21;*/
            //Console.WriteLine("Hello " + firstName + " " + lastName + "."); 
            /*Console.WriteLine($"Hello {firstName} {lastName}.");
            Console.WriteLine($"You are {age,10} years old.");
            Console.ReadKey(); */

            /*String[] ford = { "Mustang", "F-150", "Explorer" };
            String[] chrevy = { "Corvette", "Camaro", "Silverado" };
            String[] toyota = { "Corolla", "Camry", "Yaris" };*/

            /*String[,] parkingLot = { { "Mustang", "F-150", "Explorer" },
                                    { "Corvette", "Camaro", "Silverado" },
                                    { "Corolla", "Camry", "Yaris" }
                                   };
            parkingLot[0, 2] = "Fusion"; 
            foreach (String car in parkingLot)
            {
                Console.WriteLine(car); 
            }
            for (int i = 0; i < parkingLot.GetLength(0); i++)
            {
                for (int j = 0; j < parkingLot.GetLength(1); j++)
                {
                    Console.Write(parkingLot[i, j] + " "); 
                }
                Console.WriteLine(); 
            }*/

            Console.ReadKey();
        }
        class Messages
        {
            void Hello()
            {
                Console.WriteLine("Hello");
            }
            void Waiting()
            {
                Console.WriteLine("Waiting");
            }
            void Bye()
            {
                Console.WriteLine("Bye");
            }
        }
    }
}
