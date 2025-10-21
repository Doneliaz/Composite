using System;


namespace Composite.CompositeDemo
{
    public class CompoundGraphic : Graphic
    {
    // Colección de hijos (la clave del patrón Composite).
        private List<Graphic> children = new List<Graphic>();

        public void Add(Graphic child)
        {
            children.Add(child);
        }

        public void Remove(Graphic child)
        {
            children.Remove(child);
        }

        // La operación se propaga a todos los hijos.
        public override void Move(int x, int y)
        {
            foreach (var child in children)
            {
                child.Move(x, y);
            }
        }

        // La operación se propaga y combina el resultado de los hijos.
        public override string Draw()
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine("--- Drawing Group START ---");
            foreach (var child in children)
            {
                result.AppendLine(child.Draw());
            }
            result.AppendLine("--- Drawing Group END ---");
            return result.ToString();
        }
    }
    
}