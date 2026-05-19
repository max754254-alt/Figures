using System.Windows.Media;

namespace Figure.Models
{
    public abstract class FigureModel
    {
        public abstract string Name { get; }
        public abstract Geometry CreateGeometry(double size);
    }

    public class CircleFigure : FigureModel
    {
        public override string Name => "Круг";
        public override Geometry CreateGeometry(double size)
        {
            double r = size / 2;
            return new EllipseGeometry(new System.Windows.Point(r, r), r, r);
        }
    }

    public class EllipseFigure : FigureModel
    {
        public override string Name => "Эллипс";
        public override Geometry CreateGeometry(double size)
        {
            double rx = size / 2;
            double ry = size / 3;
            return new EllipseGeometry(new System.Windows.Point(rx, ry), rx, ry);
        }
    }

    public class TriangleFigure : FigureModel
    {
        public override string Name => "Треугольник";
        public override Geometry CreateGeometry(double size)
        {
            var geo = new StreamGeometry();
            using (var ctx = geo.Open())
            {
                ctx.BeginFigure(new System.Windows.Point(size / 2, 0), true, true);
                ctx.LineTo(new System.Windows.Point(size, size), true, false);
                ctx.LineTo(new System.Windows.Point(0, size), true, false);
            }
            geo.Freeze();
            return geo;
        }
    }

    public class SquareFigure : FigureModel
    {
        public override string Name => "Квадрат";
        public override Geometry CreateGeometry(double size)
        {
            return new RectangleGeometry(new System.Windows.Rect(0, 0, size, size));
        }
    }

    public class RectangleFigure : FigureModel
    {
        public override string Name => "Прямоугольник";
        public override Geometry CreateGeometry(double size)
        {
            return new RectangleGeometry(new System.Windows.Rect(0, 0, size, size * 0.6));
        }
    }
}
