namespace Aoc26
{
    internal record Vertex
    {
        internal readonly int x;
        internal readonly int y;
        public Vertex(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public override string ToString()
        {
            return $"({x},{y})";
        }
    }

    internal record Line
    {
        internal readonly Vertex a;
        internal readonly Vertex b;

        public Line(Vertex a, Vertex b)
        {
            this.a = a;
            this.b = b;
        }

        public Vertex GetVector()
        {
            return new Vertex(b.x - a.x, b.y - a.y);
        }

        public override string ToString()
        {
            return $"[{a};{b}-{GetVector()}]";
        }
    }

    internal record Triangle
    {
        internal readonly Vertex a;
        internal readonly Vertex b;
        internal readonly Vertex c;
        internal readonly Vertex vector;

        public Triangle(Vertex a, Vertex b, Vertex c, Vertex vector)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.vector = vector;
        }

        public override string ToString()
        {
            return $"[{a};{b};{c}]";
        }
    }

    internal record Square
    {
        internal readonly Vertex a;
        internal readonly Vertex b;
        internal readonly Vertex c;
        internal readonly Vertex d;

        public Square(Vertex a, Vertex b, Vertex c, Vertex d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }

        public override string ToString()
        {
            return $"[{a};{b};{c};{d}]";
        }
    }

    public class Day3
    {
        public long GetSolution(string[] input)
        {
            const char corner = '#';
            List<Vertex> vertices = [];
            List<Line> lines = [];
            List<Triangle> triangles = [];
            List<Square> squares = [];
            for (int y = 0; y < input.Length; y++)
            {
                for (int x = 0; x < input.Length; x++)
                {
                    if (input[y][x] == corner)
                    {
                        vertices.Add(new Vertex(x, y));
                    }
                }
            }

            foreach (var vertex in vertices)
            {
                var matches = vertices.Where(v => v.x == vertex.x && v.y > vertex.y);
                lines.AddRange(matches.Select(m => new Line(vertex, m)));
            }

            foreach (var line in lines)
            {
                var matches = vertices.Where(v => v.y == line.b.y && v.x > line.b.x &&
                    //Side-length must match
                    (line.b.y - line.a.y) == (v.x - line.b.x)
                );
                triangles.AddRange(matches.Select(m => new Triangle(line.a, line.b, m, line.GetVector())));
            }

            foreach (var triangle in triangles)
            {
                var matches = vertices.Where(v => v.x == triangle.c.x && v.y == triangle.a.y);
                squares.AddRange(matches.Select(m => new Square(triangle.a, triangle.b, triangle.c, m)));
            }

            return squares.Count;
        }


        public long GetSolutionPart2(string[] input)
        {
            const char corner = '#';
            List<Vertex> vertices = [];
            List<Line> lines = [];
            List<Triangle> triangles = [];
            List<Square> squares = [];
            for (int y = 0; y < input.Length; y++)
            {
                for (int x = 0; x < input.Length; x++)
                {
                    if (input[y][x] == corner)
                    {
                        vertices.Add(new Vertex(x, y));
                    }
                }
            }

            foreach (var vertex in vertices)
            {
                var matches = vertices.Where(v => v.x <= vertex.x && v.y > vertex.y);
                lines.AddRange(matches.Select(m => new Line(vertex, m)));
            }

            foreach (var line in lines)
            {
                var x = line.b.x + line.GetVector().y;
                var y = line.b.y - line.GetVector().x;
                var match = vertices.SingleOrDefault(v => v.x == x && v.y == y);
                if (match != null)
                {
                    triangles.Add(new Triangle(line.a, line.b, match, line.GetVector()));
                }
            }

            foreach (var triangle in triangles)
            {
                var x = triangle.c.x - triangle.vector.x;
                var y = triangle.c.y - triangle.vector.y;
                var match = vertices.SingleOrDefault(v => v.x == x && v.y == y);
                if (match != null)
                {
                    squares.Add(new Square(triangle.a, triangle.b, triangle.c, match));
                }
            }

            return squares.Count;
        }
    }
}
