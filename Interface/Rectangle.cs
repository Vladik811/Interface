using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Interface
{
    public class Rectangle : Figure, IMove
    {
        public Point[] Coords { get; set; }
        public Rectangle(string color, int thickness, Point[] coords) :
            base(color, thickness)
        {
            Coords = coords;
        }
        public void Down()
        {
            foreach (var point in Coords)
            {
                point.Y--;
            }
        }

        public override void Draw(string color, int thickness)
        {
            Console.ForegroundColor = (ConsoleColor)Enum.Parse(typeof(ConsoleColor), color, true);
            Console.WriteLine($"Малюємо прямокутник з координатами: {string.Join(", ", Coords)}, товщиною {Thickness}");
            Console.ResetColor();
        }

        public void Left()
        {
            foreach (var point in Coords)
            {
                point.X--;
            }
        }

        public void Right()
        {
            foreach (var point in Coords)
            {
                point.X++;
            }
        }

        public void Up()
        {
            foreach (var point in Coords)
            {
                point.Y++;
            }
        }
    }

}
