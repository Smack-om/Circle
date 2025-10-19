using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircleClass
{
    internal class Circle
    {
        private double radius;

        public double Radius
        {
            get => radius;
            set
            {
                if (value > 0)
                {
                    radius = value;
                }
                else
                {
                    Console.WriteLine("Радиус должен быть больше 0!");
                }
            }
        }
        public Circle(double radius)
        {
            this.Radius = radius;
        }

        public void GetArea()
        {
            double area = Math.PI * radius * radius;
            Console.WriteLine($"Площадь круга: {area}.");
        }
    }
}
