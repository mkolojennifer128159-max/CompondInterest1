using System;

class Program
{
    static void Main(string[] args)
    {
        double principal, rate, years, compoundInterest, amount;

        Console.Write("Enter Principal Amount: ");
        principal = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Rate of Interest: ");
        rate = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Time (Years): ");
        years = Convert.ToDouble(Console.ReadLine());

        amount = principal * Math.Pow((1 + rate / 100), years);
        compoundInterest = amount - principal;

        Console.WriteLine("Compound Interest is: " + compoundInterest);
        Console.ReadLine();
    }
}
