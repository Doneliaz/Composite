using System;

namespace Composite.CompositeDemo
{
    public abstract class Graphic
    {
        // Las operaciones que son comunes.
        public abstract void Move(int x, int y);
        public abstract string Draw(); // Devolveremos un string para representar la acción Draw
    }
}