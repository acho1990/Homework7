using System;

namespace Homework7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region homework1

            Console.WriteLine("Enter radius :");
            int radius = int.Parse(Console.ReadLine());
            int diameter = radius * 2;
            int s1SideOfSquare = diameter;
            int s2diagonalOfSquare = diameter;
            int s1AreaOfSquare = s1SideOfSquare * s1SideOfSquare;
            int s2AreaOfSquare = s2diagonalOfSquare * s2diagonalOfSquare / 2;
            int differenceBetweenAreas = s1AreaOfSquare - (s2diagonalOfSquare * s2diagonalOfSquare / 2);

            Console.WriteLine("Side of square S1 is :" + s1SideOfSquare);
            Console.WriteLine("Area of square S1 is :" + s1AreaOfSquare);
            Console.WriteLine("Area of square S1 is :" + s2AreaOfSquare);
            Console.WriteLine("Difference between the areas of a square is : " + differenceBetweenAreas);

            #endregion homework1


            #region homework2

            //Console.WriteLine(" Enter number of wins :");
            //int numberOfWins = int.Parse(Console.ReadLine());
            //Console.WriteLine(" Enter number of draws :");
            //int numberOfDraws = int.Parse(Console.ReadLine());
            //Console.WriteLine(" Enter number of loses :");
            //int numberOfLoses = int.Parse(Console.ReadLine());

            //int win = 3;
            //int draw = 1;
            //int lose = 0;

            //int points = numberOfWins * 3 + numberOfDraws * 1 + numberOfLoses * 0;

            //Console.WriteLine("Total points :" + points);


            #endregion homework2


            #region homework3




            /////////////////////////////////////
            ///

            #endregion homework3





            #region homework4



            //int[] weekDays = new int[7] { 8, 8, 9, 11, 9, 10, 7 };

            ////foreach (var day in weekDays)
            ////{

            ////    Console.WriteLine(day);

            ////}


            //int sumLastTwo = 0;
            //int sumFirstFive = 0;
            //int overtime = 5;
            //int totalOvertime = 0;




            //for (int i = weekDays.Length - 2; i < weekDays.Length; i++)
            //{
            //    if (weekDays[i] <= 8) 
            //    {

            //        sumLastTwo += weekDays[i] * 20;
            //    }
            //    else
            //    {
            //        sumLastTwo += (8 * 20) + ((weekDays[i] - 8) * overtime);
            //    }
            //        sumLastTwo += weekDays[i];

            //}

            //// გავამრავლოთ ოცზე, რადგან შაბათ კვირას ორმაგი ხელფასი ირიცხება

            //sumLastTwo = sumLastTwo * 20;

            //Console.WriteLine("The amount earned from Saturday to Sunday is: " + sumLastTwo);



            //for (int i = 0; i < 5; i++)
            //{
            //    if (weekDays[i] <= 8) 
            //    {
            //        sumFirstFive += weekDays[i] * 10;
            //    }
            //    else 
            //    {
            //        sumFirstFive += (8 * 10) + ((weekDays[i] - 8) * overtime);
            //    }


            //}

            //// გავამრავლოთ 10-ზე

            //int result = sumFirstFive * 10;

            //Console.WriteLine("The amount earned from Monday to Friday is: " + result);






            //foreach (var day in weekDays)
            //{

            //    if (day > 8)
            //    {
            //        int overtimeAmount = (day - 8) * overtime;
            //        totalOvertime += overtimeAmount;
            //        Console.WriteLine("Overtime amount is: " + overtimeAmount);
            //    }
            //    else
            //    {
            //        Console.WriteLine("No overtime");
            //    }

            //}


            //int totalAmount = result + sumLastTwo + totalOvertime;
            //Console.WriteLine("Total amount earned in a week is: " + totalAmount);




            #endregion homework4







        }
    }
}
