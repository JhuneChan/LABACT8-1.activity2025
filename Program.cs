using System;
using System.Collections.Generic;

namespace ShapeCalculator
{ 
    abstract class Shape
    {
        double height { get; set; }
        double width  { get; set; }

        abstract public double CalculateSurface();
    }
    class Rectangle : Shape
    {
        double h { get; set; }
        double w  { get; set; }
        public Rectangle(double h, double w)
        {
            this.h = h;
            this.w  = w;
        }
        public override double CalculateSurface()
        {
            double area = h * w;
            return area;
        }
    }
    class Triangle : Shape
    {
        double h { get; set; }
        double w  { get; set; }
        public Triangle(double h, double w)
        {
            this.h = h;
            this.w  = w;
        }
        public override double CalculateSurface()
        {
            double area = (h * w) / 2;
            return area;
        }
    }
    class Circle : Shape
    {
        double h { get; set; }
        double w { get; set; }
        
        public Circle(double r) 
        {
            this.h = r;
            this.w = r;
        }
        public override double CalculateSurface()
        {
            double area = Math.PI * h * w;
            return area;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            double rh, rw, th, tw, r;
            //Rectangle
            while (true)
            {
                Console.WriteLine("RECTANGLE");
                Console.Write("Enter height: ");
                rh = double.Parse(Console.ReadLine());
                Console.Write("Enter width: ");
                rw = double.Parse(Console.ReadLine());
                if (rh > 0 && rw > 0) break;
                {
                    Console.WriteLine("Height and/or width must be a positive number.");
                }
            }

            //Triangle 

            while (true)
            {
                Console.WriteLine("\nTRIANGLE");
                Console.Write("Enter height: ");
                th = double.Parse(Console.ReadLine());
                Console.Write("Enter width: ");
                tw = double.Parse(Console.ReadLine());
                if (th > 0 && tw > 0) break;
                {
                    Console.WriteLine("Height and/or width must be a positive number.");
                }
            }

            //Circle
            while (true)
            {
                Console.WriteLine("\nCIRCLE");
                Console.Write("Enter radius: ");
                r = double.Parse(Console.ReadLine());
                if (r > 0) break;
                {
                    Console.WriteLine("Radius must be a positive number.");
                }
            }

                string[] shape = { "Rectangle", "Triangle", "Circle" };

                Shape[] shapes = new Shape[3];
                shapes[0] = new Rectangle(rh, rw);
                shapes[1] = new Triangle(th, tw);
                shapes[2] = new Circle(r);

                Console.WriteLine("\n");
                double[] areas = new double[shapes.Length];
                for (int i = 0; i < shapes.Length; i++)
                {
                    areas[i] = shapes[i].CalculateSurface();
                    Console.WriteLine($"Area of {shape[i]}: {areas[i]}");
                }
            
        }
    }


}

















