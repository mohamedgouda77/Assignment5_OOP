using Assignment5_OOP.Q1_Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5_OOP.Q1_Classes
{
    internal class Circle : ICircle
    {
      public double Area { get ; set ; } 
      public double X { get ; set ; }
        

        public void DisplayShapeinfo()
        {
            Area = (3.14) * (X * X);
            Console.WriteLine($"The Area Of Circle Is { Area} "); 
        }
    }
}
