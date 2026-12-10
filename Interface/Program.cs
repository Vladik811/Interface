using Interface;

string[] color = new string[] { "Red", "Yellow", "Green", "Blue"};
int thickness = 1;
Point start = new Point(0, 0);
Point end = new Point(0, 0);
Point[] coords = new Point[] { };
Point center = new Point(0, 0);
int radius = 1;

Line line = new Line(color[0], thickness, start, end);
Triangle triangle = new Triangle(color[1], thickness, coords);
Rectangle rectangle = new Rectangle(color[2], thickness, coords);
Circle circle = new Circle(color[3], thickness, center, radius);

Figure[] figure = new Figure[] { line, triangle, rectangle, circle };

for (int i = 0; i < figure.Length; i++)
{
    figure[i].Draw(color[i], thickness);
}