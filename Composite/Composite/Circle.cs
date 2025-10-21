using System;


namespace Composite.CompositeDemo
{
    public class Circle : Dot
    {
        private int Radius { get; set; }

        public Circle(int x, int y, int radius) : base(x, y)
        {
            Radius = radius;
        }

        public override string Draw()
        {
            return $"Drawing a Circle with radius {Radius} at ({X}, {Y}).";
        }
    }   
}