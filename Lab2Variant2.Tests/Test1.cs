using GeometryLib;

namespace Lab2Variant2.Tests;

[TestClass]
public sealed class SegmentMathTests
{
    [TestMethod]
    public void FindIntersection_ReturnsPoint_ForCrossingSegments()
    {
        var s1 = new Segment(new PointD(0, 0), new PointD(4, 4));
        var s2 = new Segment(new PointD(0, 4), new PointD(4, 0));

        var kind = SegmentMath.FindIntersection(s1, s2, out var point);

        Assert.AreEqual(IntersectionKind.Point, kind);
        Assert.AreEqual(2.0, point.X, 1e-6);
        Assert.AreEqual(2.0, point.Y, 1e-6);
    }

    [TestMethod]
    public void FindIntersection_ReturnsNone_ForParallelSegments()
    {
        var s1 = new Segment(new PointD(0, 0), new PointD(4, 0));
        var s2 = new Segment(new PointD(0, 1), new PointD(4, 1));

        var kind = SegmentMath.FindIntersection(s1, s2, out _);

        Assert.AreEqual(IntersectionKind.None, kind);
    }

    [TestMethod]
    public void FindIntersection_ReturnsOverlap_ForCollinearOverlappingSegments()
    {
        var s1 = new Segment(new PointD(0, 0), new PointD(5, 0));
        var s2 = new Segment(new PointD(3, 0), new PointD(7, 0));

        var kind = SegmentMath.FindIntersection(s1, s2, out _);

        Assert.AreEqual(IntersectionKind.Overlap, kind);
    }

    [TestMethod]
    public void CalculateAngleDegrees_ReturnsNinety_ForPerpendicularSegments()
    {
        var s1 = new Segment(new PointD(0, 0), new PointD(1, 0));
        var s2 = new Segment(new PointD(0, 0), new PointD(0, 1));

        var angle = SegmentMath.CalculateAngleDegrees(s1, s2);

        Assert.AreEqual(90.0, angle, 1e-6);
    }
}
