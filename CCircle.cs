using System;

namespace MyLibrary
{
    public class CCircle
    {
        private double radius;
        private double centerX;
        private double centerY;

        public CCircle()
        {
            radius = 0;
            centerX = 0;
            centerY = 0;
        }

        public CCircle(double radius, double x, double y)
        {
            this.radius = radius;
            this.centerX = x;
            this.centerY = y;
        }

        public double Radius
        {
            get { return radius; }
            set { radius = value; }
        }

        public double CenterX
        {
            get { return centerX; }
            set { centerX = value; }
        }

        public double CenterY
        {
            get { return centerY; }
            set { centerY = value; }
        }

        public virtual double Area()
        {
            return Math.PI * radius * radius;
        }

        public virtual double Circumference()
        {
            return 2 * Math.PI * radius;
        }

        public bool Compare(CCircle other)
        {
            return this.radius == other.radius;
        }

        public static CCircle operator +(CCircle a, CCircle b)
        {
            return new CCircle(a.radius + b.radius, a.centerX, a.centerY);
        }

        public static CCircle operator *(CCircle a, double k)
        {
            return new CCircle(a.radius * k, a.centerX, a.centerY);
        }

        public virtual void Show()
        {
            Console.WriteLine($"Коло: радіус = {radius}, центр = ({centerX}, {centerY})");
            Console.WriteLine($"Площа = {Area():F2}, Довжина = {Circumference():F2}");
        }
    }
}