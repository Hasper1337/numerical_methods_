using System.Text;

namespace GraphPlotter;

/// <summary>Лаб. 8 (задание 2): численное вычисление второй производной формулами O(h²) и O(h⁴) на трёх шагах.</summary>
public partial class Lab81Control : UserControl
{
    public Lab81Control()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!Util.InDesigner) Solve();
    }

    void btnSolve_Click(object sender, EventArgs e) => Solve();

    void btnReset_Click(object sender, EventArgs e) => Util.Try(() =>
    {
        var exact = Util.Compile(txtExact.Text);
        double x = Util.Num(txtX, "x");
        FitToRange(exact, Math.Min(0, x - 0.5), Math.Max(1, x + 0.5));
    });

    void Solve() => Util.Try(() =>
    {
        var f = Util.Compile(txtFormula.Text);
        var exactFn = Util.Compile(txtExact.Text);
        double x = Util.Num(txtX, "x");
        double h1 = Util.Num(txtH1, "h₁");
        double h2 = Util.Num(txtH2, "h₂");
        double h3 = Util.Num(txtH3, "h₃");

        if (h1 <= 0 || h2 <= 0 || h3 <= 0)
            throw new ArgumentException("Все три шага h₁, h₂, h₃ должны быть положительными.");

        double exact = exactFn(x);
        double[] hs = { h1, h2, h3 };

        grid.Rows.Clear();
        var sb = new StringBuilder($"x = {x:G10}\r\nТочное f″(x) = {exact:G12}\r\n");

        graph.ClearAll();
        graph.Curves.Add(new Curve(exactFn, Color.RoyalBlue));

        foreach (double h in hs)
        {
            double d2 = Methods.SecondDerivative2ndOrder(f, x, h);
            double d4 = Methods.SecondDerivative4thOrder(f, x, h);
            grid.Rows.Add(h.ToString("G6"), d2.ToString("G12"), d4.ToString("G12"), exact.ToString("G12"));
            sb.AppendLine($"h={h:G6}: O(h²)={d2:G12}; O(h⁴)={d4:G12}");
            graph.Markers.Add(new Marker(x, d2, Color.Firebrick));
            graph.Markers.Add(new Marker(x, d4, Color.ForestGreen, Star: true));
        }

        txtOutput.Text = sb.ToString();
        FitToRange(exactFn, Math.Min(0, x - 0.5), Math.Max(1, x + 0.5));
    });

    void FitToRange(Func<double, double> f, double a, double b)
    {
        var pts = new List<(double X, double Y)>();
        const int samples = 200;
        for (int i = 0; i <= samples; i++)
        {
            double xx = a + (b - a) * i / samples;
            double yy = f(xx);
            if (double.IsFinite(yy)) pts.Add((xx, yy));
        }
        if (pts.Count > 0) graph.FitTo(pts);
        else graph.ResetView();
    }
}
