namespace GeometryLib;

public readonly record struct PointD(double X, double Y);

public readonly record struct Segment(PointD Start, PointD End);

public enum IntersectionKind
{
    None = 0,
    Point = 1,
    Overlap = 2
}

public static class SegmentMath
{
    private const double Eps = 1e-9;

    public static IntersectionKind FindIntersection(
        Segment first,
        Segment second,
        out PointD intersectionPoint)
    {
        var p = first.Start;
        var r = Subtract(first.End, first.Start);
        var q = second.Start;
        var s = Subtract(second.End, second.Start);

        var rxs = Cross(r, s);
        var qMinusP = Subtract(q, p);
        var qMinusPCrossR = Cross(qMinusP, r);

        if (Math.Abs(rxs) < Eps && Math.Abs(qMinusPCrossR) < Eps)
        {
            // Collinear segments: check overlap by projections.
            if (HasOverlap(first, second))
            {
                intersectionPoint = new PointD(double.NaN, double.NaN);
                return IntersectionKind.Overlap;
            }

            intersectionPoint = default;
            return IntersectionKind.None;
        }

        if (Math.Abs(rxs) < Eps)
        {
            intersectionPoint = default;
            return IntersectionKind.None;
        }

        var t = Cross(qMinusP, s) / rxs;
        var u = Cross(qMinusP, r) / rxs;

        if (t >= -Eps && t <= 1 + Eps && u >= -Eps && u <= 1 + Eps)
        {
            intersectionPoint = new PointD(p.X + t * r.X, p.Y + t * r.Y);
            return IntersectionKind.Point;
        }

        intersectionPoint = default;
        return IntersectionKind.None;
    }

    public static double CalculateAngleDegrees(Segment first, Segment second)
    {
        var v1 = Subtract(first.End, first.Start);
        var v2 = Subtract(second.End, second.Start);

        var len1 = Length(v1);
        var len2 = Length(v2);
        if (len1 < Eps || len2 < Eps)
        {
            throw new ArgumentException("Нулевой отрезок не задает направление.");
        }

        var cos = Dot(v1, v2) / (len1 * len2);
        cos = Math.Clamp(cos, -1.0, 1.0);
        return Math.Acos(cos) * 180.0 / Math.PI;
    }

    private static bool HasOverlap(Segment first, Segment second)
    {
        var minAx = Math.Min(first.Start.X, first.End.X);
        var maxAx = Math.Max(first.Start.X, first.End.X);
        var minAy = Math.Min(first.Start.Y, first.End.Y);
        var maxAy = Math.Max(first.Start.Y, first.End.Y);

        var minBx = Math.Min(second.Start.X, second.End.X);
        var maxBx = Math.Max(second.Start.X, second.End.X);
        var minBy = Math.Min(second.Start.Y, second.End.Y);
        var maxBy = Math.Max(second.Start.Y, second.End.Y);

        var overlapX = maxAx + Eps >= minBx && maxBx + Eps >= minAx;
        var overlapY = maxAy + Eps >= minBy && maxBy + Eps >= minAy;
        return overlapX && overlapY;
    }

    private static PointD Subtract(PointD a, PointD b) => new(a.X - b.X, a.Y - b.Y);
    private static double Dot(PointD a, PointD b) => a.X * b.X + a.Y * b.Y;
    private static double Cross(PointD a, PointD b) => a.X * b.Y - a.Y * b.X;
    private static double Length(PointD v) => Math.Sqrt(v.X * v.X + v.Y * v.Y);
}
