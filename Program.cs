using System;
using System.Collections.Generic;
using System.Text;

namespace lab._5
{

    
    using GeometryLibrary;
    class Program
    {
       
        static void PrintFigureInfo(Figure fig)
        {
            Console.WriteLine($"Figura: {fig.GetType().Name}");
            Console.WriteLine($"S: {fig.GetArea():F2}");
            Console.WriteLine($"P: {fig.GetPerimeter():F2}");
            
        }

        static void Main()
        {
            
            Figure trap = new Trapezoid(6, 8, 9, 5, 4);
            Figure circ = new Circle(7);

            
            PrintFigureInfo(trap);
            PrintFigureInfo(circ);
        }
    }
}
