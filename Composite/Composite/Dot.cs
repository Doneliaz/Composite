using System;


namespace Composite.CompositeDemo
{
    public class Dot : Graphic
    {
        protected int X { get; set; }
        protected int Y { get; set; }

        public Dot(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override void Move(int x, int y)
        {
            X += x;
            Y += y;
        }

        public override string Draw()
        {
            return $"Drawing a Dot at ({X}, {Y}).";
        }
    }
}