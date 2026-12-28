using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Integral {
  public partial class IntegralMethod : Form {
    private enum MethodKind {
      Rectangle,
      Trapezoid,
      Simpson
    }

    private class HistoryItem {
      public MethodKind Kind { get; set; }
      public string Title { get; set; }
      public int Splits { get; set; }
      public double IntegralValue { get; set; }
      public bool Optimal { get; set; }

      public override string ToString() {
        string tag = Optimal ? " [ОПТ]" : "";
        return $"{Title} | n={Splits} | I={IntegralValue:F5}{tag}";
      }
    }

    private string _activeExpr;
    private double _activeA;
    private double _activeB;
    private readonly List<HistoryItem> _records = new List<HistoryItem>();

    public IntegralMethod() {
      InitializeComponent();
    }

    private void MiCalc_Click(object sender, EventArgs e) {
      try {
        if (!ReadDouble(tbA.Text, out double a))
          throw new Exception("Нижняя граница 'a' должна быть вещественным числом.");
        if (!ReadDouble(tbB.Text, out double b))
          throw new Exception("Верхняя граница 'b' должна быть вещественным числом.");
        if (!ReadDouble(tbEps.Text, out double eps) || eps <= 0)
          throw new Exception("Точность 'e' должна быть положительным числом.");
        if (a >= b)
          throw new Exception("Границы заданы неверно: должно выполняться a < b.");
        if (string.IsNullOrWhiteSpace(tbFunc.Text))
          throw new Exception("Введите формулу функции f(x).");
        if (!cbRectangle.Checked && !cbTrapezoid.Checked && !cbSimpson.Checked)
          throw new Exception("Отметьте хотя бы один метод вычисления.");

        string expr = tbFunc.Text;
        EvalSafe(expr, a);
        EvalSafe(expr, b);

        _activeExpr = expr;
        _activeA = a;
        _activeB = b;
        _records.Clear();
        lbHistory.Items.Clear();

        List<string> summaryLines = new List<string>();

        if (cbRectangle.Checked) {
          HistoryItem best = FindOptimal(expr, a, b, eps, MethodKind.Rectangle, "Прямоуг.");
          summaryLines.Add($"Прямоуг.: I = {best.IntegralValue:F6} (n={best.Splits})");
        }

        if (cbTrapezoid.Checked) {
          HistoryItem best = FindOptimal(expr, a, b, eps, MethodKind.Trapezoid, "Трапеции");
          summaryLines.Add($"Трапеции: I = {best.IntegralValue:F6} (n={best.Splits})");
        }

        if (cbSimpson.Checked) {
          HistoryItem best = FindOptimal(expr, a, b, eps, MethodKind.Simpson, "Симпсона");
          summaryLines.Add($"Симпсона: I = {best.IntegralValue:F6} (n={best.Splits})");
        }

        lblOutput.Text = string.Join(Environment.NewLine, summaryLines);

        foreach (HistoryItem item in _records) {
          lbHistory.Items.Add(item);
        }

        if (lbHistory.Items.Count > 0) {
          lbHistory.SelectedIndex = lbHistory.Items.Count - 1;
        }
      } catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private HistoryItem FindOptimal(string expr, double a, double b, double eps, MethodKind kind, string title) {
      int splits = 2;
      double prev = CalculateIntegral(expr, a, b, splits, kind);

      HistoryItem last = new HistoryItem {
        Kind = kind,
        Title = title,
        Splits = splits,
        IntegralValue = prev,
        Optimal = false
      };
      _records.Add(last);

      const int limit = 65536;
      while (splits < limit) {
        splits *= 2;
        double current = CalculateIntegral(expr, a, b, splits, kind);
        bool done = Math.Abs(current - prev) <= eps;

        last = new HistoryItem {
          Kind = kind,
          Title = title,
          Splits = splits,
          IntegralValue = current,
          Optimal = done || splits >= limit
        };
        _records.Add(last);

        if (done) break;
        prev = current;
      }

      return last;
    }

    private double CalculateIntegral(string expr, double a, double b, int splits, MethodKind kind) {
      double step = (b - a) / splits;
      double total = 0;

      if (kind == MethodKind.Rectangle) {
        for (int index = 0; index < splits; index++) {
          double mid = a + (index + 0.5) * step;
          total += EvalSafe(expr, mid);
        }
        return total * step;
      }

      if (kind == MethodKind.Trapezoid) {
        total = 0.5 * (EvalSafe(expr, a) + EvalSafe(expr, b));
        for (int index = 1; index < splits; index++) {
          total += EvalSafe(expr, a + index * step);
        }
        return total * step;
      }

      total = EvalSafe(expr, a) + EvalSafe(expr, b);
      for (int index = 1; index < splits; index++) {
        double y = EvalSafe(expr, a + index * step);
        total += (index % 2 == 0) ? 2.0 * y : 4.0 * y;
      }
      return total * step / 3.0;
    }

    private void LbHistory_SelectedIndexChanged(object sender, EventArgs e) {
      if (string.IsNullOrEmpty(_activeExpr)) return;
      if (!(lbHistory.SelectedItem is HistoryItem selected)) return;
      DrawChart(_activeExpr, _activeA, _activeB, selected);
    }

    private void DrawChart(string expr, double a, double b, HistoryItem item) {
      Series funcSeries = chartIntegral.Series["FuncSeries"];
      Series partSeries = chartIntegral.Series["PartSeries"];
      funcSeries.Points.Clear();
      partSeries.Points.Clear();

      double pad = (b - a) * 0.1;
      double minX = a - pad;
      double maxX = b + pad;
      if (Math.Abs(maxX - minX) < 0.1) {
        minX -= 1;
        maxX += 1;
      }

      ChartArea area = chartIntegral.ChartAreas["IntegralArea"];
      area.AxisX.Minimum = Math.Round(minX, 3);
      area.AxisX.Maximum = Math.Round(maxX, 3);

      int samples = 500;
      double dx = (maxX - minX) / samples;
      for (int idx = 0; idx <= samples; idx++) {
        double x = minX + idx * dx;
        try {
          double y = IntegralEvaluator.Eval(expr, x);
          if (!double.IsNaN(y) && !double.IsInfinity(y) && Math.Abs(y) < 1e5) {
            funcSeries.Points.AddXY(x, y);
          }
        } catch { }
      }

      int visibleSplits = Math.Min(item.Splits, 128);
      double step = (b - a) / visibleSplits;
      partSeries.LegendText = $"{item.Title} (n = {item.Splits})";

      if (item.Kind == MethodKind.Rectangle) {
        for (int idx = 0; idx < visibleSplits; idx++) {
          double xLeft = a + idx * step;
          double xRight = xLeft + step;
          double yMid = IntegralEvaluator.Eval(expr, (xLeft + xRight) / 2.0);
          partSeries.Points.AddXY(xLeft, 0);
          partSeries.Points.AddXY(xLeft, yMid);
          partSeries.Points.AddXY(xRight, yMid);
          partSeries.Points.AddXY(xRight, 0);
        }
      } else if (item.Kind == MethodKind.Trapezoid) {
        for (int idx = 0; idx < visibleSplits; idx++) {
          double xLeft = a + idx * step;
          double xRight = xLeft + step;
          double yLeft = IntegralEvaluator.Eval(expr, xLeft);
          double yRight = IntegralEvaluator.Eval(expr, xRight);
          partSeries.Points.AddXY(xLeft, 0);
          partSeries.Points.AddXY(xLeft, yLeft);
          partSeries.Points.AddXY(xRight, yRight);
          partSeries.Points.AddXY(xRight, 0);
        }
      } else {
        int segments = Math.Max(1, visibleSplits / 2);
        double segWidth = (b - a) / segments;
        for (int idx = 0; idx < segments; idx++) {
          double x0 = a + idx * segWidth;
          double x2 = x0 + segWidth;
          double x1 = (x0 + x2) / 2.0;
          double y0 = IntegralEvaluator.Eval(expr, x0);
          double y1 = IntegralEvaluator.Eval(expr, x1);
          double y2 = IntegralEvaluator.Eval(expr, x2);

          partSeries.Points.AddXY(x0, 0);
          for (int sub = 0; sub <= 8; sub++) {
            double x = x0 + (sub / 8.0) * segWidth;
            double l0 = (x - x1) * (x - x2) / ((x0 - x1) * (x0 - x2));
            double l1 = (x - x0) * (x - x2) / ((x1 - x0) * (x1 - x2));
            double l2 = (x - x0) * (x - x1) / ((x2 - x0) * (x2 - x1));
            partSeries.Points.AddXY(x, y0 * l0 + y1 * l1 + y2 * l2);
          }
          partSeries.Points.AddXY(x2, 0);
        }
      }

      area.RecalculateAxesScale();
    }

    private void MiGen_Click(object sender, EventArgs e) {
      Random rnd = new Random();
      string[] presets = {
        "x^2 + 2",
        "sin(x) + 3",
        "0.5*x^3 - x + 4",
        "cos(x) + 0.4*x + 2",
        "exp(0.25*x)"
      };
      int a = rnd.Next(-2, 2);
      int b = a + rnd.Next(2, 6);

      tbA.Text = a.ToString();
      tbB.Text = b.ToString();
      tbEps.Text = "0,001";
      tbFunc.Text = presets[rnd.Next(presets.Length)];
    }

    private void MiClear_Click(object sender, EventArgs e) {
      tbFunc.Clear();
      tbA.Clear();
      tbB.Clear();
      tbEps.Clear();
      _activeExpr = null;
      _records.Clear();
      lbHistory.Items.Clear();
      chartIntegral.Series["FuncSeries"].Points.Clear();
      chartIntegral.Series["PartSeries"].Points.Clear();
      lblOutput.Text = "Нажмите «Рассчитать»";
    }

    private void MiExit_Click(object sender, EventArgs e) {
      Close();
    }

    private static double EvalSafe(string expr, double x) {
      double y = IntegralEvaluator.Eval(expr, x);
      if (double.IsNaN(y) || double.IsInfinity(y))
        throw new Exception($"Функция не определена в точке x = {x:F4}.");
      return y;
    }

    private static bool ReadDouble(string text, out double value) {
      value = 0;
      if (string.IsNullOrWhiteSpace(text)) return false;
      string clean = text.Trim().Replace(',', '.');
      if (!double.TryParse(clean, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return false;
      return !double.IsNaN(value) && !double.IsInfinity(value);
    }

    private class IntegralEvaluator {
      private readonly string _text;
      private readonly double _x;
      private int _pos;

      private IntegralEvaluator(string text, double x) {
        _text = text.Replace(" ", "").ToLowerInvariant();
        _x = x;
        _pos = 0;
      }

      public static double Eval(string expr, double x) {
        IntegralEvaluator parser = new IntegralEvaluator(expr, x);
        double res = parser.ParseSum();
        if (parser._pos < parser._text.Length)
          throw new Exception($"Неожиданный символ '{parser._text[parser._pos]}' в формуле.");
        return res;
      }

      private double ParseSum() {
        double left = ParseProduct();
        while (_pos < _text.Length && (_text[_pos] == '+' || _text[_pos] == '-')) {
          char op = _text[_pos++];
          double right = ParseProduct();
          left = op == '+' ? left + right : left - right;
        }
        return left;
      }

      private double ParseProduct() {
        double left = ParseUnary();
        while (_pos < _text.Length && (_text[_pos] == '*' || _text[_pos] == '/')) {
          char op = _text[_pos++];
          double right = ParseUnary();
          left = op == '*' ? left * right : left / right;
        }
        return left;
      }

      private double ParseUnary() {
        if (_pos < _text.Length && _text[_pos] == '+') {
          _pos++;
          return ParseUnary();
        }
        if (_pos < _text.Length && _text[_pos] == '-') {
          _pos++;
          return -ParseUnary();
        }
        return ParsePower();
      }

      private double ParsePower() {
        double left = ParseAtom();
        if (_pos < _text.Length && _text[_pos] == '^') {
          _pos++;
          double right = ParseUnary();
          return Math.Pow(left, right);
        }
        return left;
      }

      private double ParseAtom() {
        if (_pos >= _text.Length) throw new Exception("Незавершённая формула.");

        if (_text[_pos] == '(') {
          _pos++;
          double val = ParseSum();
          if (_pos >= _text.Length || _text[_pos] != ')')
            throw new Exception("Отсутствует закрывающая скобка ')'.");
          _pos++;
          return val;
        }

        if (char.IsDigit(_text[_pos]) || _text[_pos] == '.' || _text[_pos] == ',') {
          int start = _pos;
          while (_pos < _text.Length && (char.IsDigit(_text[_pos]) || _text[_pos] == '.' || _text[_pos] == ',')) _pos++;
          string numStr = _text.Substring(start, _pos - start).Replace(',', '.');
          if (!double.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double num))
            throw new Exception($"Некорректное число '{numStr}'.");
          return num;
        }

        if (char.IsLetter(_text[_pos])) {
          int start = _pos;
          while (_pos < _text.Length && char.IsLetter(_text[_pos])) _pos++;
          string token = _text.Substring(start, _pos - start);

          if (token == "x") return _x;
          if (token == "pi") return Math.PI;
          if (token == "e") return Math.E;

          if (_pos < _text.Length && _text[_pos] == '(') {
            _pos++;
            double arg = ParseSum();
            if (_pos >= _text.Length || _text[_pos] != ')')
              throw new Exception($"Нет ')' после функции {token}.");
            _pos++;
            return ApplyFunc(token, arg);
          }

          throw new Exception($"Неизвестный элемент '{token}'.");
        }

        throw new Exception($"Недопустимый символ '{_text[_pos]}'.");
      }

      private static double ApplyFunc(string name, double v) {
        switch (name) {
          case "sin": return Math.Sin(v);
          case "cos": return Math.Cos(v);
          case "tan":
          case "tg": return Math.Tan(v);
          case "ctg": return 1.0 / Math.Tan(v);
          case "exp": return Math.Exp(v);
          case "ln": return Math.Log(v);
          case "log": return Math.Log10(v);
          case "sqrt": return Math.Sqrt(v);
          case "abs": return Math.Abs(v);
          default: throw new Exception($"Неизвестная функция '{name}'.");
        }
      }
    }
  }
}


