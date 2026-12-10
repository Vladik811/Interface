using System;
using System.Collections.Generic;
using System.Text;

namespace Interface
{
    public class Circle : Figure, IMove
    {
        public Point Center { get; set; }
        public int Radius { get; set; }
        public Circle(string color, int thickness, Point center, int radius) :
           base(color, thickness)
        {
            Center = center;
            Radius = radius;
        }

        public override void Draw(string color, int thickness)
        {
            Console.ForegroundColor = (ConsoleColor)Enum.Parse(typeof(ConsoleColor), color, true);
            Console.WriteLine($"Малюємо круг з центром: {Center}, радіус: {Radius} товщиною {Thickness}");
            Console.ResetColor();
        }

        public void Up()
        {
            Center.Y++;
        }

        public void Down()
        {
            Center.Y--;

        }

        public void Left()
        {
            Center.X--;

        }

        public void Right()
        {
            Center.X++;

        }
    }

}
