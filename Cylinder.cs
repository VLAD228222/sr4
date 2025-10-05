using System;

namespace MyLibrary
{
    public class Cylinder : CCircle
    {
        private double height;

        public Cylinder() : base()
        {
            height = 0;
        }

        public Cylinder(double radius, double x, double y, double height)
            : base(radius, x, y)
        {
            this.height = height;
        }

        public double Height
        {
            get { return height; }
            set { height = value; }
        }

        public double Volume()
        {
            return Math.PI * Math.Pow(Radius, 2) * height;
        }

        public double SurfaceArea()
        {
            return 2 * Math.PI * Radius * (height + Radius);
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Висота = {height}");
            Console.WriteLine($"Об’єм = {Volume():F2}, Площа поверхні = {SurfaceArea():F2}");
        }
    }
}