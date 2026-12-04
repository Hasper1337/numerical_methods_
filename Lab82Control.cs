namespace GraphPlotter;

/// <summary>Лаб. 8 (ОДУ, таблица 3, вариант 1): y' = sin(x + exp(x + y²)), y(0) = 1, x ∈ [0; 1], метод Эйлера.</summary>
public partial class Lab82Control : UserControl
{
    List<(double X, double Y)> lastPoints = new();

    public Lab82Control()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!Util.InDesigner) Solve();
    }

    void btnSolve_Click(object sender, EventArgs e) => Solve();

    void btnReset_Click(object sender, EventArgs e)
    {
        if (lastPoints.Count > 0) graph.FitTo(lastPoints);
        else graph.ResetView();
    }

    void Solve() => Util.Try(() =>
    {
        double h = Util.Num(txtStep, "шаг h");
        if (h <= 0 || h > 1)
            throw new ArgumentException("Шаг h должен быть больше 0 и не больше 1.");

        static double OdeRight(double x, double y) => Math.Sin(x + Math.Exp(x + y * y));

        var rows = Methods.EulerOde(OdeRight, 0.0, 1.0, 1.0, h, out double actualH, out int steps, out double yEnd);

        grid.Rows.Clear();
        lastPoints = new List<(double X, double Y)>(rows.Count);
        foreach (var r in rows)
        {
            grid.Rows.Add(r.Index, r.X.ToString("G8"), r.Y.ToString("G12"), r.Dy.ToString("G12"));
            lastPoints.Add((r.X, r.Y));
        }

        txtOutput.Text = $"Метод Эйлера\r\nШаг: {actualH:G8}\r\nКоличество шагов: {steps}\r\ny(1) ≈ {yEnd:G15}";

        graph.ClearAll();
        graph.PointSets.Add(new PointSet(lastPoints, Color.RoyalBlue, Radius: 3.5f, Line: true));
        graph.FitTo(lastPoints);
    });
}
