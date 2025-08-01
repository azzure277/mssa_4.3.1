using System;

namespace mssa_4._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// Input customer details
            Console.Write("Enter Customer ID: ");
            string customerId = Console.ReadLine();

            Console.Write("Enter Customer Name: ");
            string customerName = Console.ReadLine();

            Console.Write("Enter Units Consumed: ");
            if (!int.TryParse(Console.ReadLine(), out int unitsConsumed) || unitsConsumed < 0)
            {
                Console.WriteLine("Invalid input for units consumed.");
                return;
            }

            //// Calculate charge per unit
            double chargePerUnit;
            if (unitsConsumed < 200)
                chargePerUnit = 1.20;
            else if (unitsConsumed < 400)
                chargePerUnit = 1.50;
            else if (unitsConsumed < 600)
                chargePerUnit = 1.80;
            else
                chargePerUnit = 2.00;

            ///// Calculate bill
            double billAmount = unitsConsumed * chargePerUnit;
            double surcharge = 0;

            if (billAmount > 400)
            {
                surcharge = billAmount * 0.15;
            }

            double netAmount = billAmount + surcharge;

            ////// Display bill
            Console.WriteLine("\nElectricity Bill");
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Customer ID      : {customerId}");
            Console.WriteLine($"Customer Name    : {customerName}");
            Console.WriteLine($"Units Consumed   : {unitsConsumed}");
            Console.WriteLine($"Amount Charges   : ${billAmount:F2}");
            Console.WriteLine($"Surcharge Amount : ${surcharge:F2}");
            Console.WriteLine($"Net Amount Paid  : ${netAmount:F2}");
        }
    }
}
