#nullable disable
namespace GraphPlotter
{
    partial class Lab81Control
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
            lblExact = new System.Windows.Forms.Label();
            txtExact = new System.Windows.Forms.TextBox();
            btnSolve = new System.Windows.Forms.Button();
            btnReset = new System.Windows.Forms.Button();
            lblX = new System.Windows.Forms.Label();
            txtX = new System.Windows.Forms.TextBox();
            lblH1 = new System.Windows.Forms.Label();
            txtH1 = new System.Windows.Forms.TextBox();
            lblH2 = new System.Windows.Forms.Label();
            txtH2 = new System.Windows.Forms.TextBox();
            lblH3 = new System.Windows.Forms.Label();
            txtH3 = new System.Windows.Forms.TextBox();
            panelRight = new System.Windows.Forms.Panel();
            grid = new System.Windows.Forms.DataGridView();
            colH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colD2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colD4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colExact = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            panelTop.Controls.Add(lblExact);
            panelTop.Controls.Add(txtExact);
            panelTop.Controls.Add(btnSolve);
            panelTop.Controls.Add(btnReset);
            panelTop.Controls.Add(lblX);
            panelTop.Controls.Add(txtX);
            panelTop.Controls.Add(lblH1);
            panelTop.Controls.Add(txtH1);
            panelTop.Controls.Add(lblH2);
            panelTop.Controls.Add(txtH2);
            panelTop.Controls.Add(lblH3);
            panelTop.Controls.Add(txtH3);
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
            txtFormula.Location = new System.Drawing.Point(52, 8);
            txtFormula.Name = "txtFormula";
            txtFormula.Size = new System.Drawing.Size(220, 23);
            txtFormula.TabIndex = 1;
            txtFormula.Text = "x^2-3-2*cos(2*pi*x)";
            // 
            // lblExact
            // 
            lblExact.AutoSize = true;
            lblExact.Location = new System.Drawing.Point(282, 12);
            lblExact.Name = "lblExact";
            lblExact.Size = new System.Drawing.Size(44, 15);
            lblExact.TabIndex = 2;
            lblExact.Text = "f''(x) =";
            // 
            // txtExact
            // 
            txtExact.Location = new System.Drawing.Point(330, 8);
            txtExact.Name = "txtExact";
            txtExact.Size = new System.Drawing.Size(220, 23);
            txtExact.TabIndex = 3;
            txtExact.Text = "2+8*pi^2*cos(2*pi*x)";
            // 
            // btnSolve
            // 
            btnSolve.Location = new System.Drawing.Point(562, 6);
            btnSolve.Name = "btnSolve";
            btnSolve.Size = new System.Drawing.Size(185, 26);
            btnSolve.TabIndex = 4;
            btnSolve.Text = "Вычислить 2-ю производную";
            btnSolve.UseVisualStyleBackColor = true;
            btnSolve.Click += btnSolve_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new System.Drawing.Point(755, 6);
            btnReset.Name = "btnReset";
            btnReset.Size = new System.Drawing.Size(115, 26);
            btnReset.TabIndex = 5;
            btnReset.Text = "Сбросить вид";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // lblX
            // 
            lblX.AutoSize = true;
            lblX.Location = new System.Drawing.Point(8, 46);
            lblX.Name = "lblX";
            lblX.Size = new System.Drawing.Size(22, 15);
            lblX.TabIndex = 6;
            lblX.Text = "x =";
            // 
            // txtX
            // 
            txtX.Location = new System.Drawing.Point(34, 42);
            txtX.Name = "txtX";
            txtX.Size = new System.Drawing.Size(65, 23);
            txtX.TabIndex = 7;
            txtX.Text = "0.25";
            // 
            // lblH1
            // 
            lblH1.AutoSize = true;
            lblH1.Location = new System.Drawing.Point(110, 46);
            lblH1.Name = "lblH1";
            lblH1.Size = new System.Drawing.Size(28, 15);
            lblH1.TabIndex = 8;
            lblH1.Text = "h₁ =";
            // 
            // txtH1
            // 
            txtH1.Location = new System.Drawing.Point(142, 42);
            txtH1.Name = "txtH1";
            txtH1.Size = new System.Drawing.Size(65, 23);
            txtH1.TabIndex = 9;
            txtH1.Text = "0.1";
            // 
            // lblH2
            // 
            lblH2.AutoSize = true;
            lblH2.Location = new System.Drawing.Point(218, 46);
            lblH2.Name = "lblH2";
            lblH2.Size = new System.Drawing.Size(28, 15);
            lblH2.TabIndex = 10;
            lblH2.Text = "h₂ =";
            // 
            // txtH2
            // 
            txtH2.Location = new System.Drawing.Point(250, 42);
            txtH2.Name = "txtH2";
            txtH2.Size = new System.Drawing.Size(65, 23);
            txtH2.TabIndex = 11;
            txtH2.Text = "0.05";
            // 
            // lblH3
            // 
            lblH3.AutoSize = true;
            lblH3.Location = new System.Drawing.Point(326, 46);
            lblH3.Name = "lblH3";
            lblH3.Size = new System.Drawing.Size(28, 15);
            lblH3.TabIndex = 12;
            lblH3.Text = "h₃ =";
            // 
            // txtH3
            // 
            txtH3.Location = new System.Drawing.Point(358, 42);
            txtH3.Name = "txtH3";
            txtH3.Size = new System.Drawing.Size(65, 23);
            txtH3.TabIndex = 13;
            txtH3.Text = "0.025";
            // 
            // panelRight
            // 
            panelRight.Controls.Add(grid);
            panelRight.Controls.Add(txtOutput);
            panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            panelRight.Location = new System.Drawing.Point(450, 76);
            panelRight.Name = "panelRight";
            panelRight.Size = new System.Drawing.Size(450, 524);
            panelRight.TabIndex = 1;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            colH,
            colD2,
            colD4,
            colExact});
            grid.Dock = System.Windows.Forms.DockStyle.Fill;
            grid.Location = new System.Drawing.Point(0, 120);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.Size = new System.Drawing.Size(450, 404);
            grid.TabIndex = 1;
            // 
            // colH
            // 
            colH.HeaderText = "Шаг h";
            colH.Name = "colH";
            colH.ReadOnly = true;
            // 
            // colD2
            // 
            colD2.HeaderText = "O(h²)";
            colD2.Name = "colD2";
            colD2.ReadOnly = true;
            // 
            // colD4
            // 
            colD4.HeaderText = "O(h⁴)";
            colD4.Name = "colD4";
            colD4.ReadOnly = true;
            // 
            // colExact
            // 
            colExact.HeaderText = "Точное f″(x)";
            colExact.Name = "colExact";
            colExact.ReadOnly = true;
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
            txtOutput.Size = new System.Drawing.Size(450, 120);
            txtOutput.TabIndex = 0;
            // 
            // graph
            // 
            graph.Dock = System.Windows.Forms.DockStyle.Fill;
            graph.Location = new System.Drawing.Point(0, 76);
            graph.Name = "graph";
            graph.Size = new System.Drawing.Size(450, 524);
            graph.TabIndex = 0;
            // 
            // Lab81Control
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(graph);
            Controls.Add(panelRight);
            Controls.Add(panelTop);
            Name = "Lab81Control";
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
        private System.Windows.Forms.Label lblExact;
        private System.Windows.Forms.TextBox txtExact;
        private System.Windows.Forms.Button btnSolve;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.Label lblH1;
        private System.Windows.Forms.TextBox txtH1;
        private System.Windows.Forms.Label lblH2;
        private System.Windows.Forms.TextBox txtH2;
        private System.Windows.Forms.Label lblH3;
        private System.Windows.Forms.TextBox txtH3;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colD2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colD4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExact;
        private GraphControl graph;
    }
}
