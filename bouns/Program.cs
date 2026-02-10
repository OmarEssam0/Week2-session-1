using System.Numerics;

namespace bouns
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //smart parking system
            string[] vehicleType = ["Car", "MotorCycle", "Truck"];
            int PriceOfCar = 10;
            int PriceOfMotorCycle = 5;
            int PriceOfTruck = 20;
            double extraTimePerHour = 50;
            double priceInHour = 0;
            int silverDiscount = 10;
            int goldDiscount = 20;

            Console.WriteLine("Choice Type Of Vehicle");
            Console.WriteLine("1 - Car");
            Console.WriteLine("2- MotorCycle");
            Console.WriteLine("3- Truck");
            int numberOfChoice = Convert.ToInt32(Console.ReadLine());
            string vehicle;




            if (numberOfChoice >= 1 && numberOfChoice <= 3)
            {
                vehicle = vehicleType[numberOfChoice - 1];
            }
            else
            {
                Console.WriteLine("Invalid Number");
                return;
            }

            switch (vehicle)
            {
                case "Car":
                    priceInHour = PriceOfCar;
                    break;
                case "MotorCycle":
                    priceInHour = PriceOfMotorCycle;
                    break;
                case "Truck":
                    priceInHour = PriceOfTruck;
                    break;
            }


            Console.WriteLine("Enter Time u Stay In Park :");
            int TimeInMall = Convert.ToInt32(Console.ReadLine());
            double price = 0;
            int extraHour = 0;

            if (TimeInMall <= 2 && TimeInMall > 0)
            {
                price = priceInHour * TimeInMall;
            }
            else if (TimeInMall > 2)
            {
                extraHour = TimeInMall - 2;
                extraTimePerHour =( extraTimePerHour / 100 * extraHour ) * priceInHour ;
                price = priceInHour * TimeInMall + extraTimePerHour;
            }
            else
            {
                return;
            }



            Console.WriteLine("Show Me Your MemberShip");
            Console.WriteLine("0 - None");
            Console.WriteLine("1- Silver");
            Console.WriteLine("2- Gold");
            int memberShipNumber = Convert.ToInt32(Console.ReadLine());
            string memberShip;
            switch (memberShipNumber)
            {
                case 0:
                    memberShip = "None";
                    price = price;
                    break;
                case 1:
                    memberShip = "Silver";
                    price = price - (price * silverDiscount / 100);
                    break;
                case 2:
                    memberShip = "Gold";
                    price = price - (price * goldDiscount / 100);
                    break;
                default:
                    Console.WriteLine("Invalid number");
                    return;
            }


            Console.WriteLine("=============================================");
            Console.WriteLine($"Total parking hours is: {TimeInMall}");
            Console.WriteLine($"Vehicle type is: {vehicle}");
            Console.WriteLine($"Final price is: {price}");


        }
    }
}
