using System.Globalization;
using GeometryLib;

namespace Lab2Variant2.WinForms;

public partial class Form1 : Form
{
    private readonly TextBox[] _inputs = new TextBox[8];
    private readonly Label _resultLabel = new();

    public Form1()
    {
        InitializeComponent();
        BuildUi();
    }

    private void BuildUi()
    {
        Text = "ЛР2 Вариант 2: пересечение отрезков";
        Width = 860;
        Height = 500;

        var labels = new[]
        {
            "x1", "y1", "x2", "y2",
            "x3", "y3", "x4", "y4"
        };

        for (var i = 0; i < labels.Length; i++)
        {
            var row = i / 4;
            var col = i % 4;
            var x = 20 + col * 200;
            var y = 20 + row * 70;

            var lbl = new Label
            {
                Left = x,
                Top = y,
                Width = 120,
                Text = $"{labels[i]}:"
            };
            Controls.Add(lbl);

            var tb = new TextBox
            {
                Left = x + 40,
                Top = y - 3,
                Width = 120
            };
            _inputs[i] = tb;
            Controls.Add(tb);
        }

        var calculate = new Button
        {
            Left = 20,
            Top = 180,
            Width = 220,
            Height = 35,
            Text = "Вычислить"
        };
        calculate.Click += Calculate_Click;
        Controls.Add(calculate);

        _resultLabel.Left = 20;
        _resultLabel.Top = 240;
        _resultLabel.Width = 780;
        _resultLabel.Height = 180;
        _resultLabel.Text = "Результат:";
        Controls.Add(_resultLabel);
    }

    private void Calculate_Click(object? sender, EventArgs e)
    {
        try
        {
            var values = _inputs.Select(Parse).ToArray();
            var s1 = new Segment(new PointD(values[0], values[1]), new PointD(values[2], values[3]));
            var s2 = new Segment(new PointD(values[4], values[5]), new PointD(values[6], values[7]));

            var kind = SegmentMath.FindIntersection(s1, s2, out var point);
            var angle = SegmentMath.CalculateAngleDegrees(s1, s2);

            var intersectionText = kind switch
            {
                IntersectionKind.Point => $"Точка пересечения: ({point.X:F3}; {point.Y:F3})",
                IntersectionKind.Overlap => "Бесконечно много точек пересечения (отрезки накладываются).",
                _ => "Точки пересечения нет (отрезки параллельны или не пересекаются)."
            };

            _resultLabel.Text = $"{intersectionText}{Environment.NewLine}Угол между отрезками: {angle:F3}°";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static double Parse(TextBox textBox)
    {
        var normalized = textBox.Text.Trim().Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
        {
            throw new ArgumentException($"Некорректное число: \"{textBox.Text}\"");
        }

        return value;
    }
}
