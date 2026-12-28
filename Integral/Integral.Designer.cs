namespace Integral {
  partial class IntegralMethod {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    private void InitializeComponent() {
      System.Windows.Forms.DataVisualization.Charting.ChartArea area = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
      System.Windows.Forms.DataVisualization.Charting.Legend legend = new System.Windows.Forms.DataVisualization.Charting.Legend();
      System.Windows.Forms.DataVisualization.Charting.Series sFunc = new System.Windows.Forms.DataVisualization.Charting.Series();
      System.Windows.Forms.DataVisualization.Charting.Series sPart = new System.Windows.Forms.DataVisualization.Charting.Series();
      this.menuStrip1 = new System.Windows.Forms.MenuStrip();
      this.miCalc = new System.Windows.Forms.ToolStripMenuItem();
      this.miGen = new System.Windows.Forms.ToolStripMenuItem();
      this.miClear = new System.Windows.Forms.ToolStripMenuItem();
      this.miExit = new System.Windows.Forms.ToolStripMenuItem();
      this.pnlLeft = new System.Windows.Forms.Panel();
      this.gbHistory = new System.Windows.Forms.GroupBox();
      this.lbHistory = new System.Windows.Forms.ListBox();
      this.gbResults = new System.Windows.Forms.GroupBox();
      this.lblOutput = new System.Windows.Forms.Label();
      this.gbMethods = new System.Windows.Forms.GroupBox();
      this.cbSimpson = new System.Windows.Forms.CheckBox();
      this.cbTrapezoid = new System.Windows.Forms.CheckBox();
      this.cbRectangle = new System.Windows.Forms.CheckBox();
      this.gbInput = new System.Windows.Forms.GroupBox();
      this.tbEps = new System.Windows.Forms.TextBox();
      this.lblEps = new System.Windows.Forms.Label();
      this.tbB = new System.Windows.Forms.TextBox();
      this.lblB = new System.Windows.Forms.Label();
      this.tbA = new System.Windows.Forms.TextBox();
      this.lblA = new System.Windows.Forms.Label();
      this.tbFunc = new System.Windows.Forms.TextBox();
      this.lblFunc = new System.Windows.Forms.Label();
      this.chartIntegral = new System.Windows.Forms.DataVisualization.Charting.Chart();
      this.menuStrip1.SuspendLayout();
      this.pnlLeft.SuspendLayout();
      this.gbHistory.SuspendLayout();
      this.gbResults.SuspendLayout();
      this.gbMethods.SuspendLayout();
      this.gbInput.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.chartIntegral)).BeginInit();
      this.SuspendLayout();

      this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(242, 245, 249);
      this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miCalc,
            this.miGen,
            this.miClear,
            this.miExit});
      this.menuStrip1.Location = new System.Drawing.Point(0, 0);
      this.menuStrip1.Name = "menuStrip1";
      this.menuStrip1.Size = new System.Drawing.Size(1060, 24);
      this.menuStrip1.TabIndex = 0;

      this.miCalc.Name = "miCalc";
      this.miCalc.Size = new System.Drawing.Size(80, 20);
      this.miCalc.Text = "Рассчитать";
      this.miCalc.Click += new System.EventHandler(this.MiCalc_Click);

      this.miGen.Name = "miGen";
      this.miGen.Size = new System.Drawing.Size(102, 20);
      this.miGen.Text = "Сгенерировать";
      this.miGen.Click += new System.EventHandler(this.MiGen_Click);

      this.miClear.Name = "miClear";
      this.miClear.Size = new System.Drawing.Size(71, 20);
      this.miClear.Text = "Очистить";
      this.miClear.Click += new System.EventHandler(this.MiClear_Click);

      this.miExit.Name = "miExit";
      this.miExit.Size = new System.Drawing.Size(54, 20);
      this.miExit.Text = "Выход";
      this.miExit.Click += new System.EventHandler(this.MiExit_Click);

      this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
      this.pnlLeft.Controls.Add(this.gbHistory);
      this.pnlLeft.Controls.Add(this.gbResults);
      this.pnlLeft.Controls.Add(this.gbMethods);
      this.pnlLeft.Controls.Add(this.gbInput);
      this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
      this.pnlLeft.Location = new System.Drawing.Point(0, 24);
      this.pnlLeft.Name = "pnlLeft";
      this.pnlLeft.Padding = new System.Windows.Forms.Padding(10);
      this.pnlLeft.Size = new System.Drawing.Size(340, 636);
      this.pnlLeft.TabIndex = 1;

      this.gbInput.Controls.Add(this.tbEps);
      this.gbInput.Controls.Add(this.lblEps);
      this.gbInput.Controls.Add(this.tbB);
      this.gbInput.Controls.Add(this.lblB);
      this.gbInput.Controls.Add(this.tbA);
      this.gbInput.Controls.Add(this.lblA);
      this.gbInput.Controls.Add(this.tbFunc);
      this.gbInput.Controls.Add(this.lblFunc);
      this.gbInput.Dock = System.Windows.Forms.DockStyle.Top;
      this.gbInput.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.gbInput.Location = new System.Drawing.Point(10, 10);
      this.gbInput.Name = "gbInput";
      this.gbInput.Size = new System.Drawing.Size(320, 145);
      this.gbInput.TabIndex = 0;
      this.gbInput.TabStop = false;
      this.gbInput.Text = "Параметры интеграла";

      this.lblFunc.AutoSize = true;
      this.lblFunc.Location = new System.Drawing.Point(10, 24);
      this.lblFunc.Name = "lblFunc";
      this.lblFunc.Size = new System.Drawing.Size(78, 17);
      this.lblFunc.Text = "Функция f(x):";

      this.tbFunc.Font = new System.Drawing.Font("Consolas", 10F);
      this.tbFunc.Location = new System.Drawing.Point(10, 44);
      this.tbFunc.Name = "tbFunc";
      this.tbFunc.Size = new System.Drawing.Size(298, 23);
      this.tbFunc.Text = "x^2 + 2";

      this.lblA.AutoSize = true;
      this.lblA.Location = new System.Drawing.Point(10, 78);
      this.lblA.Name = "lblA";
      this.lblA.Size = new System.Drawing.Size(18, 17);
      this.lblA.Text = "a:";

      this.tbA.Location = new System.Drawing.Point(34, 75);
      this.tbA.Name = "tbA";
      this.tbA.Size = new System.Drawing.Size(110, 24);
      this.tbA.Text = "0";

      this.lblB.AutoSize = true;
      this.lblB.Location = new System.Drawing.Point(168, 78);
      this.lblB.Name = "lblB";
      this.lblB.Size = new System.Drawing.Size(19, 17);
      this.lblB.Text = "b:";

      this.tbB.Location = new System.Drawing.Point(194, 75);
      this.tbB.Name = "tbB";
      this.tbB.Size = new System.Drawing.Size(114, 24);
      this.tbB.Text = "4";

      this.lblEps.AutoSize = true;
      this.lblEps.Location = new System.Drawing.Point(10, 112);
      this.lblEps.Name = "lblEps";
      this.lblEps.Size = new System.Drawing.Size(78, 17);
      this.lblEps.Text = "Точность e:";

      this.tbEps.Location = new System.Drawing.Point(96, 109);
      this.tbEps.Name = "tbEps";
      this.tbEps.Size = new System.Drawing.Size(212, 24);
      this.tbEps.Text = "0,001";

      this.gbMethods.Controls.Add(this.cbSimpson);
      this.gbMethods.Controls.Add(this.cbTrapezoid);
      this.gbMethods.Controls.Add(this.cbRectangle);
      this.gbMethods.Dock = System.Windows.Forms.DockStyle.Top;
      this.gbMethods.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.gbMethods.Location = new System.Drawing.Point(10, 155);
      this.gbMethods.Name = "gbMethods";
      this.gbMethods.Size = new System.Drawing.Size(320, 105);
      this.gbMethods.TabIndex = 1;
      this.gbMethods.TabStop = false;
      this.gbMethods.Text = "Методы вычисления";

      this.cbRectangle.AutoSize = true;
      this.cbRectangle.Checked = true;
      this.cbRectangle.CheckState = System.Windows.Forms.CheckState.Checked;
      this.cbRectangle.Location = new System.Drawing.Point(12, 24);
      this.cbRectangle.Name = "cbRectangle";
      this.cbRectangle.Size = new System.Drawing.Size(172, 21);
      this.cbRectangle.Text = "Метод прямоугольников";

      this.cbTrapezoid.AutoSize = true;
      this.cbTrapezoid.Checked = true;
      this.cbTrapezoid.CheckState = System.Windows.Forms.CheckState.Checked;
      this.cbTrapezoid.Location = new System.Drawing.Point(12, 50);
      this.cbTrapezoid.Name = "cbTrapezoid";
      this.cbTrapezoid.Size = new System.Drawing.Size(130, 21);
      this.cbTrapezoid.Text = "Метод трапеций";

      this.cbSimpson.AutoSize = true;
      this.cbSimpson.Checked = true;
      this.cbSimpson.CheckState = System.Windows.Forms.CheckState.Checked;
      this.cbSimpson.Location = new System.Drawing.Point(12, 76);
      this.cbSimpson.Name = "cbSimpson";
      this.cbSimpson.Size = new System.Drawing.Size(192, 21);
      this.cbSimpson.Text = "Метод парабол (Симпсона)";

      this.gbResults.Controls.Add(this.lblOutput);
      this.gbResults.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.gbResults.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.gbResults.Location = new System.Drawing.Point(10, 516);
      this.gbResults.Name = "gbResults";
      this.gbResults.Size = new System.Drawing.Size(320, 110);
      this.gbResults.TabIndex = 3;
      this.gbResults.TabStop = false;
      this.gbResults.Text = "Оптимальные результаты";

      this.lblOutput.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lblOutput.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
      this.lblOutput.ForeColor = System.Drawing.Color.DarkSlateBlue;
      this.lblOutput.Location = new System.Drawing.Point(3, 20);
      this.lblOutput.Name = "lblOutput";
      this.lblOutput.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
      this.lblOutput.Size = new System.Drawing.Size(314, 87);
      this.lblOutput.Text = "Нажмите «Рассчитать»";

      this.gbHistory.Controls.Add(this.lbHistory);
      this.gbHistory.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gbHistory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.gbHistory.Location = new System.Drawing.Point(10, 260);
      this.gbHistory.Name = "gbHistory";
      this.gbHistory.Padding = new System.Windows.Forms.Padding(6);
      this.gbHistory.Size = new System.Drawing.Size(320, 256);
      this.gbHistory.TabIndex = 2;
      this.gbHistory.TabStop = false;
      this.gbHistory.Text = "История разбиений (клик для графика)";

      this.lbHistory.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lbHistory.Font = new System.Drawing.Font("Consolas", 8.5F);
      this.lbHistory.FormattingEnabled = true;
      this.lbHistory.ItemHeight = 13;
      this.lbHistory.Location = new System.Drawing.Point(6, 23);
      this.lbHistory.Name = "lbHistory";
      this.lbHistory.Size = new System.Drawing.Size(308, 227);
      this.lbHistory.SelectedIndexChanged += new System.EventHandler(this.LbHistory_SelectedIndexChanged);

      area.AxisX.Crossing = 0D;
      area.AxisX.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
      area.AxisY.Crossing = 0D;
      area.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
      area.Name = "IntegralArea";
      this.chartIntegral.ChartAreas.Add(area);
      this.chartIntegral.Dock = System.Windows.Forms.DockStyle.Fill;
      legend.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
      legend.Name = "IntegralLegend";
      this.chartIntegral.Legends.Add(legend);
      this.chartIntegral.Location = new System.Drawing.Point(340, 24);
      this.chartIntegral.Name = "chartIntegral";

      sFunc.BorderWidth = 3;
      sFunc.ChartArea = "IntegralArea";
      sFunc.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
      sFunc.Color = System.Drawing.Color.RoyalBlue;
      sFunc.Legend = "IntegralLegend";
      sFunc.LegendText = "f(x)";
      sFunc.Name = "FuncSeries";

      sPart.BorderWidth = 2;
      sPart.ChartArea = "IntegralArea";
      sPart.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
      sPart.Color = System.Drawing.Color.Crimson;
      sPart.Legend = "IntegralLegend";
      sPart.LegendText = "Разбиение";
      sPart.Name = "PartSeries";

      this.chartIntegral.Series.Add(sFunc);
      this.chartIntegral.Series.Add(sPart);
      this.chartIntegral.Size = new System.Drawing.Size(720, 636);
      this.chartIntegral.TabIndex = 2;

      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(1060, 660);
      this.Controls.Add(this.chartIntegral);
      this.Controls.Add(this.pnlLeft);
      this.Controls.Add(this.menuStrip1);
      this.MainMenuStrip = this.menuStrip1;
      this.MinimumSize = new System.Drawing.Size(840, 540);
      this.Name = "Integral";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Вычисление определённого интеграла";
      this.menuStrip1.ResumeLayout(false);
      this.menuStrip1.PerformLayout();
      this.pnlLeft.ResumeLayout(false);
      this.gbHistory.ResumeLayout(false);
      this.gbResults.ResumeLayout(false);
      this.gbMethods.ResumeLayout(false);
      this.gbMethods.PerformLayout();
      this.gbInput.ResumeLayout(false);
      this.gbInput.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.chartIntegral)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem miCalc;
    private System.Windows.Forms.ToolStripMenuItem miGen;
    private System.Windows.Forms.ToolStripMenuItem miClear;
    private System.Windows.Forms.ToolStripMenuItem miExit;
    private System.Windows.Forms.Panel pnlLeft;
    private System.Windows.Forms.GroupBox gbInput;
    private System.Windows.Forms.Label lblFunc;
    private System.Windows.Forms.TextBox tbFunc;
    private System.Windows.Forms.Label lblA;
    private System.Windows.Forms.TextBox tbA;
    private System.Windows.Forms.Label lblB;
    private System.Windows.Forms.TextBox tbB;
    private System.Windows.Forms.Label lblEps;
    private System.Windows.Forms.TextBox tbEps;
    private System.Windows.Forms.GroupBox gbMethods;
    private System.Windows.Forms.CheckBox cbRectangle;
    private System.Windows.Forms.CheckBox cbTrapezoid;
    private System.Windows.Forms.CheckBox cbSimpson;
    private System.Windows.Forms.GroupBox gbHistory;
    private System.Windows.Forms.ListBox lbHistory;
    private System.Windows.Forms.GroupBox gbResults;
    private System.Windows.Forms.Label lblOutput;
    private System.Windows.Forms.DataVisualization.Charting.Chart chartIntegral;
  }
}


