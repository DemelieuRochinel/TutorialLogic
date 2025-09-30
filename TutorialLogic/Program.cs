using System;
using System.Drawing;

namespace TutorialLogic
{
    class Program
    {

        

        public static void Main(string[] args)
        {

            Exo1();
            Exo2();
            Eox3();
            Exo4();
            Exo5();
        }

        public static void Exo1()
        {


            int limitNumber = 100;
            int count = 0;
            for (var i = 1; i <= limitNumber; i++)
            {
                if (i % 3 == 0)
                {
                    count = count + 1;
                }

            }
            Console.WriteLine("here is the number of time that we count i % 3 in 100: " + count);

        }


        public static void Exo2()
        {
            double sum = 0;

            while (true)
            {

                Console.Write("Please enter a numbers or Ok to Exit: ");
                var exit = Console.ReadLine();

                if (exit.ToLower() == "ok")
                    break;
                sum += Convert.ToDouble(exit);

            }
            Console.WriteLine(sum);
        }

        public static void Eox3()
        {


            var output = 1;
            Console.Write("Pleae can you enter the number that to do the factorial: ");
            var factorial = Convert.ToInt32(Console.ReadLine());

            for (var i = 1; i <= factorial; i++)
            {
                output = i * output;

            }
            Console.WriteLine("the factorial of 5 is: " + output);

        }

        public static void Exo4()
        {
            var random = new Random();
            var number = random.Next(1, 10);
            var numberOfGusse = 0;

            Console.WriteLine(number);

            while (numberOfGusse < 4)
            {

                Console.Write("Please enter a gusee Number: ");
                var guess = Convert.ToInt32(Console.ReadLine());

                if (guess == number)
                {
                    Console.WriteLine("You Won");

                    Console.Write("do you want to continue?: ");
                    var yesOrno = Console.ReadLine();

                    if (yesOrno == "yes")
                        continue;
                    else if (yesOrno == "no")
                        break;
                }
                else
                {
                    Console.WriteLine("You Lost");
                }
                numberOfGusse++;


            }


        }

        public static void Exo5()
        {

            Console.Write("Please Enter the seris of numbers: ");
            var number = Console.ReadLine();

            var numbers = number.Split(",");

            var max = Convert.ToInt32(numbers[0]);

            foreach(var str in numbers)
            {
                var num = Convert.ToInt32(str);
                if(num > max)
                {
                    max = num;
                }
            }
            Console.WriteLine("Max is: " + max);




        }
        

    
    }
}