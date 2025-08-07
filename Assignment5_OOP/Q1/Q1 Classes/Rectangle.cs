using Assignment5_OOP.Q1_Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5_OOP.Q1_Classes
{
    internal class Rectangle : IRectangle
    {
        public double Length { get; set; }
        public double Width { get; set; }
        public double Area { get; set; }

        public void DisplayShapeinfo()
        {
            Area = Length * Width;
            Console.WriteLine($"The Area Of Rectangle Is {Area}");
        }
    }
}
