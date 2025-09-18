using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    class ExampleOperation
    {
        public double Add(double a, double b)
        {
            return a + b;
        }
        public double Subtract(double a, double b)
        {
            return a - b;
        }
        public double Multiply(double a, double b)
        {
            return a * b;
        }
        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                return double.NaN;
            }
            return a / b;
        }
    }
    public delegate double Operation(double a, double b);
    class Program
    {
        static void Main(string[] args)
        {
            ExampleOperation calc = new ExampleOperation();

            Operation opAdd = new Operation(calc.Add);
            Operation opSub = new Operation(calc.Subtract);
            Operation opMult = new Operation(calc.Multiply);
            Operation opDiv = new Operation(calc.Divide);

            Console.Write("First number: ");
            double x = Convert.ToDouble(Console.ReadLine());
            Console.Write("Second number: ");
            double y = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("\nResults:");
            Console.WriteLine($"{x} + {y} = {opAdd(x, y)}");
            Console.WriteLine($"{x} - {y} = {opSub(x, y)}");
            Console.WriteLine($"{x} * {y} = {opMult(x, y)}");
            Console.WriteLine($"{x} / {y} = {opDiv(x, y)}");

            Console.ReadLine();
        }
    }
}
