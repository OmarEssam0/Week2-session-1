using System;

namespace simple_Menu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Simple Menu System

            Console.WriteLine("Choice Number from 1 to 4 ");
            Console.WriteLine("Choice 1 To Add Item ");
            Console.WriteLine("Choice 2 To Delete Item ");
            Console.WriteLine("Choice 3 To Update Item ");
            Console.WriteLine("Choice 4 To Exit ");

            int num = Convert.ToInt32(Console.ReadLine());

            switch (num)
            {
                case 1:
                    Console.WriteLine("Add Item");
                    break;
                case 2:
                    Console.WriteLine("Delete Item");
                    break;
                case 3:
                    Console.WriteLine("Update Item");
                    break;
                case 4:
                    Console.WriteLine("Exit");
                    break;
                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }


        }
    }
}
