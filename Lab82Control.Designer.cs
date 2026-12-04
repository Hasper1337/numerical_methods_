#nullable disable
namespace GraphPlotter
{
    partial class Lab82Control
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
            lblEquation = new System.Windows.Forms.Label();
            lblStep = new System.Windows.Forms.Label();
            txtStep = new System.Windows.Forms.TextBox();
            btnSolve = new System.Windows.Forms.Button();
            btnReset = new System.Windows.Forms.Button();
            panelRight = new System.Windows.Forms.Panel();
            grid = new System.Windows.Forms.DataGridView();
            colI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colRhs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            txtOutput = new System.Windows.Forms.TextBox();
            graph = new GraphPlotter.GraphControl();
            panelTop.SuspendLayout();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(grid)).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblEquation);
            panelTop.Controls.Add(lblStep);
            panelTop.Controls.Add(txtStep);
            panelTop.Controls.Add(btnSolve);
            panelTop.Controls.Add(btnReset);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(900, 76);
            panelTop.TabIndex = 2;
            // 
            // lblEquation
            // 
            lblEquation.AutoSize = true;
            lblEquation.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblEquation.Location = new System.Drawing.Point(8, 10);
            lblEquation.Name = "lblEquation";
            lblEquation.Size = new System.Drawing.Size(442, 17);
            lblEquation.TabIndex = 0;
            lblEquation.Text = "ОДУ (таблица 3, вариант 1):   y′ = sin(x + e^(x + y²));   y(0) = 1;   x ∈ [0; 1]";
            // 
            // lblStep
            // 
            lblStep.AutoSize = true;
            lblStep.Location = new System.Drawing.Point(8, 44);
            lblStep.Name = "lblStep";
            lblStep.Size = new System.Drawing.Size(134, 15);
            lblStep.TabIndex = 1;
            lblStep.Text = "Шаг интегрирования h =";
            // 
            // txtStep
            // 
            txtStep.Location = new System.Drawing.Point(148, 40);
            txtStep.Name = "txtStep";
            txtStep.Size = new System.Drawing.Size(80, 23);
            txtStep.TabIndex = 2;
            txtStep.Text = "0.01";
            // 
            // btnSolve
            // 
            btnSolve.Location = new System.Drawing.Point(242, 38);
            btnSolve.Name = "btnSolve";
            btnSolve.Size = new System.Drawing.Size(185, 26);
            btnSolve.TabIndex = 3;
            btnSolve.Text = "Решить методом Эйлера";
            btnSolve.UseVisualStyleBackColor = true;
            btnSolve.Click += btnSolve_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new System.Drawing.Point(438, 38);
            btnReset.Name = "btnReset";
            btnReset.Size = new System.Drawing.Size(115, 26);
            btnReset.TabIndex = 4;
            btnReset.Text = "Сбросить вид";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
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
            colI,
            colX,
            colY,
            colRhs});
            grid.Dock = System.Windows.Forms.DockStyle.Fill;
            grid.Location = new System.Drawing.Point(0, 110);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.Size = new System.Drawing.Size(430, 414);
            grid.TabIndex = 1;
            // 
            // colI
            // 
            colI.HeaderText = "i";
            colI.Name = "colI";
            colI.ReadOnly = true;
            // 
            // colX
            // 
            colX.HeaderText = "x";
            colX.Name = "colX";
            colX.ReadOnly = true;
            // 
            // colY
            // 
            colY.HeaderText = "y Эйлера";
            colY.Name = "colY";
            colY.ReadOnly = true;
            // 
            // colRhs
            // 
            colRhs.HeaderText = "Правая часть y′";
            colRhs.Name = "colRhs";
            colRhs.ReadOnly = true;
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
            // Lab82Control
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(graph);
            Controls.Add(panelRight);
            Controls.Add(panelTop);
            Name = "Lab82Control";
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
        private System.Windows.Forms.Label lblEquation;
        private System.Windows.Forms.Label lblStep;
        private System.Windows.Forms.TextBox txtStep;
        private System.Windows.Forms.Button btnSolve;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colI;
        private System.Windows.Forms.DataGridViewTextBoxColumn colX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colY;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRhs;
        private GraphControl graph;
    }
}
