using System.Text;

namespace GraphPlotter;

/// <summary>Лаб. 7: определённый интеграл методом левых прямоугольников с удвоением N до |I(2N) − I(N)| &lt; ε.</summary>
public partial class Lab7Control : UserControl
{
    public Lab7Control()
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
        var f = Util.Compile(txtFormula.Text);
        double a = Util.Num(txtA, "a"), b = Util.Num(txtB, "b");
        FitToRange(f, Math.Min(a, b), Math.Max(a, b));
    });

    void Solve() => Util.Try(() =>
    {
        var f = Util.Compile(txtFormula.Text);
        double a = Util.Num(txtA, "a");
        double b = Util.Num(txtB, "b");
        double nd = Util.Num(txtN, "N");
        double eps = Util.Num(txtEps, "ε");

        if (b <= a) throw new ArgumentException("Требуется b > a.");
        if (nd < 1 || nd > 10_000_000 || nd != Math.Truncate(nd))
            throw new ArgumentException("N должно быть положительным целым числом (от 1 до 10 000 000).");
        if (eps <= 0) throw new ArgumentException("ε должно быть положительным.");

        var rows = Methods.LeftRectanglesAdaptive(f, a, b, (int)nd, eps, out double result, out double error, out int finalN, out int iterations);

        grid.Rows.Clear();
        foreach (var r in rows)
        {
            grid.Rows.Add(
                r.Iteration,
                r.N,
                r.Value.ToString("G12"),
                r.Error.HasValue ? r.Error.Value.ToString("E6") : "—");
        }

        var sb = new StringBuilder();
        sb.AppendLine($"Интеграл ≈ {result:G15}");
        sb.AppendLine($"Оценка |I₂N − Iₙ| = {error:E6}");
        sb.AppendLine($"Разбиений N = {finalN}");
        sb.AppendLine($"Итераций удвоения: {iterations}");
        txtOutput.Text = sb.ToString();

        graph.ClearAll();
        graph.Curves.Add(new Curve(f, Color.RoyalBlue));
        graph.Markers.Add(new Marker(a, f(a), Color.ForestGreen));
        graph.Markers.Add(new Marker(b, f(b), Color.Firebrick));
        FitToRange(f, a, b);
    });

    void FitToRange(Func<double, double> f, double a, double b)
    {
        var pts = new List<(double X, double Y)>();
        const int samples = 200;
        for (int i = 0; i <= samples; i++)
        {
            double x = a + (b - a) * i / samples;
            double y = f(x);
            if (double.IsFinite(y)) pts.Add((x, y));
        }
        if (pts.Count > 0) graph.FitTo(pts);
        else graph.ResetView();
    }
}
