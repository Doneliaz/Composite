using System;

namespace Composite.NoComposite
{
        // NoComposite.cs

    // Los objetos individuales no comparten la interfaz de agrupación.

    public class SimpleDot
    {
        private int X { get; set; }
        private int Y { get; set; }

        public SimpleDot(int x, int y) { X = x; Y = y; }
        public void Move(int x, int y) { X += x; Y += y; }
        public string Draw() { return $"Drawing a SimpleDot at ({X}, {Y})."; }
    }

    public class SimpleCircle
    {
        private int X { get; set; }
        private int Y { get; set; }
        private int Radius { get; set; }

        public SimpleCircle(int x, int y, int radius) { X = x; Y = y; Radius = radius; }
        public void Move(int x, int y) { X += x; Y += y; }
        public string Draw() { return $"Drawing a SimpleCircle with radius {Radius} at ({X}, {Y})."; }
    }

    // La clase Group NO hereda de SimpleDot o SimpleCircle.
    // Por lo tanto, el cliente no puede iterar una lista mixta de elementos y grupos.
    public class GraphicGroup
    {
        // Solo puede manejar un tipo específico o necesita colecciones separadas,
        // o necesita usar 'object' y hacer casting, lo que es frágil.
        private List<SimpleDot> dots = new List<SimpleDot>();
        private List<SimpleCircle> circles = new List<SimpleCircle>();

        public void AddDot(SimpleDot dot) { dots.Add(dot); }
        public void AddCircle(SimpleCircle circle) { circles.Add(circle); }

        // El código cliente debe llamar a métodos diferentes para mover un grupo vs un SimpleDot.
        public void MoveGroup(int x, int y)
        {
            foreach (var dot in dots)
            {
                dot.Move(x, y);
            }
            foreach (var circle in circles)
            {
                circle.Move(x, y);
            }
        }

        public string DrawGroup()
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine("--- Drawing Group START (No Composite) ---");
            foreach (var dot in dots) { result.AppendLine(dot.Draw()); }
            foreach (var circle in circles) { result.AppendLine(circle.Draw()); }
            result.AppendLine("--- Drawing Group END (No Composite) ---");
            return result.ToString();
        }
    }
}