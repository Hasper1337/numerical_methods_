#nullable disable
namespace GraphPlotter
{
    partial class Lab7Control
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            panelTop = new System.Windows.Forms.Panel();
            lblFormula = new System.Windows.Forms.Label();
            txtFormula = new System.Windows.Forms.TextBox();
            btnSolve = new System.Windows.Forms.Button();
            btnReset = new System.Windows.Forms.Button();
            lblA = new System.Windows.Forms.Label();
            txtA = new System.Windows.Forms.TextBox();
            lblB = new System.Windows.Forms.Label();
            txtB = new System.Windows.Forms.TextBox();
            lblN = new System.Windows.Forms.Label();
            txtN = new System.Windows.Forms.TextBox();
            lblEps = new System.Windows.Forms.Label();
            txtEps = new System.Windows.Forms.TextBox();
            lblHint = new System.Windows.Forms.Label();
            panelRight = new System.Windows.Forms.Panel();
            grid = new System.Windows.Forms.DataGridView();
            colIter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colVal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colErr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            txtOutput = new System.Windows.Forms.TextBox();
            graph = new GraphPlotter.GraphControl();
            panelTop.SuspendLayout();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(grid)).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblFormula);
            panelTop.Controls.Add(txtFormula);
            panelTop.Controls.Add(btnSolve);
            panelTop.Controls.Add(btnReset);
            panelTop.Controls.Add(lblA);
            panelTop.Controls.Add(txtA);
            panelTop.Controls.Add(lblB);
            panelTop.Controls.Add(txtB);
            panelTop.Controls.Add(lblN);
            panelTop.Controls.Add(txtN);
            panelTop.Controls.Add(lblEps);
            panelTop.Controls.Add(txtEps);
            panelTop.Controls.Add(lblHint);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(900, 76);
            panelTop.TabIndex = 2;
            // 
            // lblFormula
            // 
            lblFormula.AutoSize = true;
            lblFormula.Location = new System.Drawing.Point(8, 12);
            lblFormula.Name = "lblFormula";
            lblFormula.Size = new System.Drawing.Size(39, 15);
            lblFormula.TabIndex = 0;
            lblFormula.Text = "f(x) =";
            // 
            // txtFormula
            // 
            txtFormula.Location = new System.Drawing.Point(55, 8);
            txtFormula.Name = "txtFormula";
            txtFormula.Size = new System.Drawing.Size(330, 23);
            txtFormula.TabIndex = 1;
            txtFormula.Text = "x^2-3-2*cos(2*pi*x)";
            // 
            // btnSolve
            // 
            btnSolve.Location = new System.Drawing.Point(395, 6);
            btnSolve.Name = "btnSolve";
            btnSolve.Size = new System.Drawing.Size(160, 26);
            btnSolve.TabIndex = 2;
            btnSolve.Text = "Вычислить интеграл";
            btnSolve.UseVisualStyleBackColor = true;
            btnSolve.Click += btnSolve_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new System.Drawing.Point(565, 6);
            btnReset.Name = "btnReset";
            btnReset.Size = new System.Drawing.Size(115, 26);
            btnReset.TabIndex = 3;
            btnReset.Text = "Сбросить вид";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // lblA
            // 
            lblA.AutoSize = true;
            lblA.Location = new System.Drawing.Point(8, 46);
            lblA.Name = "lblA";
            lblA.Size = new System.Drawing.Size(23, 15);
            lblA.TabIndex = 4;
            lblA.Text = "a =";
            // 
            // txtA
            // 
            txtA.Location = new System.Drawing.Point(34, 42);
            txtA.Name = "txtA";
            txtA.Size = new System.Drawing.Size(60, 23);
            txtA.TabIndex = 5;
            txtA.Text = "0";
            // 
            // lblB
            // 
            lblB.AutoSize = true;
            lblB.Location = new System.Drawing.Point(104, 46);
            lblB.Name = "lblB";
            lblB.Size = new System.Drawing.Size(23, 15);
            lblB.TabIndex = 6;
            lblB.Text = "b =";
            // 
            // txtB
            // 
            txtB.Location = new System.Drawing.Point(130, 42);
            txtB.Name = "txtB";
            txtB.Size = new System.Drawing.Size(60, 23);
            txtB.TabIndex = 7;
            txtB.Text = "1";
            // 
            // lblN
            // 
            lblN.AutoSize = true;
            lblN.Location = new System.Drawing.Point(200, 46);
            lblN.Name = "lblN";
            lblN.Size = new System.Drawing.Size(26, 15);
            lblN.TabIndex = 8;
            lblN.Text = "N =";
            // 
            // txtN
            // 
            txtN.Location = new System.Drawing.Point(229, 42);
            txtN.Name = "txtN";
            txtN.Size = new System.Drawing.Size(60, 23);
            txtN.TabIndex = 9;
            txtN.Text = "4";
            // 
            // lblEps
            // 
            lblEps.AutoSize = true;
            lblEps.Location = new System.Drawing.Point(299, 46);
            lblEps.Name = "lblEps";
            lblEps.Size = new System.Drawing.Size(20, 15);
            lblEps.TabIndex = 10;
            lblEps.Text = "ε =";
            // 
            // txtEps
            // 
            txtEps.Location = new System.Drawing.Point(325, 42);
            txtEps.Name = "txtEps";
            txtEps.Size = new System.Drawing.Size(75, 23);
            txtEps.TabIndex = 11;
            txtEps.Text = "0.0001";
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Location = new System.Drawing.Point(412, 46);
            lblHint.Name = "lblHint";
            lblHint.Size = new System.Drawing.Size(295, 15);
            lblHint.TabIndex = 12;
            lblHint.Text = "Метод левых прямоугольников (удвоение сетки)";
            // 
            // panelRight
            // 
            panelRight.Controls.Add(grid);
            panelRight.Controls.Add(txtOutput);
            panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            panelRight.Location = new System.Drawing.Point(470, 76);
            panelRight.Name = "panelRight";
            panelRight.Size = new System.Drawing.Size(430, 524);
            panelRight.TabIndex = 1;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            colIter,
            colN,
            colVal,
            colErr});
            grid.Dock = System.Windows.Forms.DockStyle.Fill;
            grid.Location = new System.Drawing.Point(0, 110);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.Size = new System.Drawing.Size(430, 414);
            grid.TabIndex = 1;
            // 
            // colIter
            // 
            colIter.HeaderText = "Итерация";
            colIter.Name = "colIter";
            colIter.ReadOnly = true;
            // 
            // colN
            // 
            colN.HeaderText = "N";
            colN.Name = "colN";
            colN.ReadOnly = true;
            // 
            // colVal
            // 
            colVal.HeaderText = "Iₙ";
            colVal.Name = "colVal";
            colVal.ReadOnly = true;
            // 
            // colErr
            // 
            colErr.HeaderText = "|I₂N − Iₙ|";
            colErr.Name = "colErr";
            colErr.ReadOnly = true;
            // 
            // txtOutput
            // 
            txtOutput.Dock = System.Windows.Forms.DockStyle.Top;
            txtOutput.Font = new System.Drawing.Font("Consolas", 9.5F);
            txtOutput.Location = new System.Drawing.Point(0, 0);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtOutput.Size = new System.Drawing.Size(430, 110);
            txtOutput.TabIndex = 0;
            // 
            // graph
            // 
            graph.Dock = System.Windows.Forms.DockStyle.Fill;
            graph.Location = new System.Drawing.Point(0, 76);
            graph.Name = "graph";
            graph.Size = new System.Drawing.Size(470, 524);
            graph.TabIndex = 0;
            // 
            // Lab7Control
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(graph);
            Controls.Add(panelRight);
            Controls.Add(panelTop);
            Name = "Lab7Control";
            Size = new System.Drawing.Size(900, 600);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(grid)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblFormula;
        private System.Windows.Forms.TextBox txtFormula;
        private System.Windows.Forms.Button btnSolve;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Label lblN;
        private System.Windows.Forms.TextBox txtN;
        private System.Windows.Forms.Label lblEps;
        private System.Windows.Forms.TextBox txtEps;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colErr;
        private GraphControl graph;
    }
}
