using System;
using System.Collections.Generic;
using System.Text;

namespace Interface
{
    public abstract class Figure
    {
        string color;
        int thickness;

        public Figure(string color, int thickness)
        {
            this.color = color;
            this.thickness = thickness;
        }

        public string Color { get; set; }
        public int Thickness { get; set; }

        public abstract void Draw(string color, int thickness);
        
    }
}
