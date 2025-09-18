using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fp_18._09
{
    class Program
    {
        public class Point
        {
            private double x;
            private double y;
            public Point()
            {
                x = 0;
                y = 0;
            }
            public Point(double x, double y)
            {
                this.x = x;
                this.y = y;
            }
            public void seeCord(double x, double y)
            {
                this.x = x;
                this.y = y;
            }
            public void Print()
            {
                Console.WriteLine($"тоцка: ({x:F2} , {y:F2})");
            }
            public void Translate(double dx, double dy)
            {
                x += dx;
                y += dy;
            }
            public void Rotate(double angleRad, double unused = 0)
            {
                double newX = x * Math.Cos(angleRad) - y * Math.Sin(angleRad);
                double newY = x * Math.Sin(angleRad) - y * Math.Cos(angleRad);
                x = newX;
                y = newY;
            }
            public void Scale(double kx, double ky)
            {
                x *= kx;
                y *= ky;
            }
        }
        public delegate void Transformation(double a, double b);
        static void Main(string[] args)
        {
            Point p = new Point(2, 3);
            Console.WriteLine("Start Point: ");
            p.Print();

            Transformation tTranslate = new Transformation(p.Translate);
            Transformation tRotate = new Transformation(p.Rotate);
            Transformation tScale = new Transformation(p.Scale);

            Console.WriteLine("\nAfter translation with (5, -2):");
            tTranslate(5, -2);
            p.Print();

            Console.WriteLine("\nAfter rotation on 90 degrees:");
            tRotate(Math.PI / 2, 0);
            p.Print();

            Console.WriteLine("\nAfter scaling with (2,0.5):");
            tScale(2, 0.5);
            p.Print();

            Console.ReadLine();
        }
    }
}
