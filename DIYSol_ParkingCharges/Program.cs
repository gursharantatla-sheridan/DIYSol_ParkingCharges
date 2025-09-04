namespace DIYSol_ParkingCharges
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double totalCharges = 0;

            do
            {
                Console.Write("Enter number of hours parked (-1 to exit): ");
                int hours = Convert.ToInt32(Console.ReadLine());

                if (hours == -1)
                    break;

                double charges = CalculateCharges(hours);
                totalCharges += charges;

                Console.WriteLine("\nCharges: " + charges.ToString("C"));
                Console.WriteLine("Running Total: " + totalCharges.ToString("C"));
            } while (true);
        }

        static double CalculateCharges(int hours)
        {
            // upto 3 hrs, charge is $2
            double charges = 2;

            if (hours > 3)
            {
                // calculate hours above 3 hours
                int additionalHours = hours - 3;

                // each additional hour is $0.50
                // plus $2 for the first 3 hrs
                charges = additionalHours * 0.5 + 2;

                // if charges go beyond $10, reset to $10
                if (charges > 10)
                    charges = 10;
            }

            return charges;
        }
    }
}
