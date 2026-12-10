using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Interface
{
    public class Line : Figure, IMove
    {
        public Point Start { get; set; }
        public Point End { get; set; }

        public Line(string color, int thickness, Point start, Point end) :
            base(color, thickness)
        {
            Start = start;
            End = end;
        }
        public void Down()
        {
            Start.Y--;
            End.Y--;
        }

        public override void Draw(string color, int thickness)
        {
            Console.ForegroundColor = (ConsoleColor)Enum.Parse(typeof(ConsoleColor), color, true);
            Console.WriteLine($"Малюємо лінію з координатами: {Start} <> {End}, товщиною {Thickness}");
            Console.ResetColor();
        }

        public void Left()
        {
            Start.X--;
            End.X--;
        }

        public void Right()
        {
            Start.X++;
            End.X++;
        }

        public void Up()
        {
            Start.Y++;
            End.Y++;
        }
    }

}
