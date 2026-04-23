using System;
using System.Collections.Generic;
using System.Text;

namespace lab._5
{
    using System;

    namespace GeometryLibrary
    {
        public abstract class Figure
        {
            
            public abstract double GetArea();
            public abstract double GetPerimeter();
        }

        public class Trapezoid : Figure
        {
            
            private double A, B, C, D, H;

            public double SideA => A;
            public double Height => H;

            public Trapezoid(double a, double b, double c, double d, double h)
            {
                A = a; B = b; C = c; D = d; H = h;
            }

            public override double GetArea() => ((B + B) / 2) * H;
            public override double GetPerimeter() => A + B + C + D;
        }

        public class Circle : Figure
        {
            private double _radius;
            public double Radius => _radius;

            public Circle(double r) => _radius = r;

            public override double GetArea() => Math.PI * _radius * _radius;
            public override double GetPerimeter() => 2 * Math.PI * _radius;
        }
    }
}
