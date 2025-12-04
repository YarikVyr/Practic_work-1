namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPageLinear = new TabPage();
            txtZ_L = new TextBox();
            txtY_L = new TextBox();
            txtResult_L = new TextBox();
            btnCalculateLinear = new Button();
            txtX_L = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tabPageBranching = new TabPage();
            txtResult_B = new TextBox();
            btnCalculateBranching = new Button();
            groupBoxFunction = new GroupBox();
            rbExp = new RadioButton();
            rbSqr = new RadioButton();
            rbCos = new RadioButton();
            txtY_B = new TextBox();
            txtX_B = new TextBox();
            tabControl1.SuspendLayout();
            tabPageLinear.SuspendLayout();
            tabPageBranching.SuspendLayout();
            groupBoxFunction.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageLinear);
            tabControl1.Controls.Add(tabPageBranching);
            tabControl1.Location = new Point(139, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(471, 426);
            tabControl1.TabIndex = 0;
            // 
            // tabPageLinear
            // 
            tabPageLinear.Controls.Add(txtZ_L);
            tabPageLinear.Controls.Add(txtY_L);
            tabPageLinear.Controls.Add(txtResult_L);
            tabPageLinear.Controls.Add(btnCalculateLinear);
            tabPageLinear.Controls.Add(txtX_L);
            tabPageLinear.Controls.Add(label3);
            tabPageLinear.Controls.Add(label2);
            tabPageLinear.Controls.Add(label1);
            tabPageLinear.Location = new Point(4, 29);
            tabPageLinear.Name = "tabPageLinear";
            tabPageLinear.Padding = new Padding(3);
            tabPageLinear.Size = new Size(463, 393);
            tabPageLinear.TabIndex = 0;
            tabPageLinear.Text = "Линейный алгоритм";
            tabPageLinear.UseVisualStyleBackColor = true;
            // 
            // txtZ_L
            // 
            txtZ_L.Location = new Point(115, 87);
            txtZ_L.Name = "txtZ_L";
            txtZ_L.Size = new Size(125, 27);
            txtZ_L.TabIndex = 9;
            // 
            // txtY_L
            // 
            txtY_L.Location = new Point(115, 56);
            txtY_L.Name = "txtY_L";
            txtY_L.Size = new Size(125, 27);
            txtY_L.TabIndex = 8;
            // 
            // txtResult_L
            // 
            txtResult_L.Location = new Point(30, 174);
            txtResult_L.Name = "txtResult_L";
            txtResult_L.ReadOnly = true;
            txtResult_L.Size = new Size(125, 27);
            txtResult_L.TabIndex = 7;
            // 
            // btnCalculateLinear
            // 
            btnCalculateLinear.Location = new Point(30, 130);
            btnCalculateLinear.Name = "btnCalculateLinear";
            btnCalculateLinear.Size = new Size(94, 29);
            btnCalculateLinear.TabIndex = 6;
            btnCalculateLinear.Text = "Расчёт α";
            btnCalculateLinear.UseVisualStyleBackColor = true;
            btnCalculateLinear.Click += btnCalculateLinear_Click;
            // 
            // txtX_L
            // 
            txtX_L.Location = new Point(115, 25);
            txtX_L.Name = "txtX_L";
            txtX_L.Size = new Size(125, 27);
            txtX_L.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 90);
            label3.Name = "label3";
            label3.Size = new Size(56, 20);
            label3.TabIndex = 2;
            label3.Text = "Ввод Z";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 59);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 1;
            label2.Text = "Ввод Y";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 28);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 0;
            label1.Text = "Ввод X";
            // 
            // tabPageBranching
            // 
            tabPageBranching.Controls.Add(txtResult_B);
            tabPageBranching.Controls.Add(btnCalculateBranching);
            tabPageBranching.Controls.Add(groupBoxFunction);
            tabPageBranching.Controls.Add(txtY_B);
            tabPageBranching.Controls.Add(txtX_B);
            tabPageBranching.Location = new Point(4, 29);
            tabPageBranching.Name = "tabPageBranching";
            tabPageBranching.Padding = new Padding(3);
            tabPageBranching.Size = new Size(463, 393);
            tabPageBranching.TabIndex = 1;
            tabPageBranching.Text = "Разветвляющийся алгоритм";
            tabPageBranching.UseVisualStyleBackColor = true;
            // 
            // txtResult_B
            // 
            txtResult_B.Location = new Point(27, 302);
            txtResult_B.Name = "txtResult_B";
            txtResult_B.ReadOnly = true;
            txtResult_B.Size = new Size(125, 27);
            txtResult_B.TabIndex = 4;
            // 
            // btnCalculateBranching
            // 
            btnCalculateBranching.Location = new Point(27, 255);
            btnCalculateBranching.Name = "btnCalculateBranching";
            btnCalculateBranching.Size = new Size(103, 29);
            btnCalculateBranching.TabIndex = 3;
            btnCalculateBranching.Text = "вычислить k";
            btnCalculateBranching.UseVisualStyleBackColor = true;
            btnCalculateBranching.Click += btnCalculateBranching_Click_1;
            // 
            // groupBoxFunction
            // 
            groupBoxFunction.Controls.Add(rbExp);
            groupBoxFunction.Controls.Add(rbSqr);
            groupBoxFunction.Controls.Add(rbCos);
            groupBoxFunction.Location = new Point(27, 114);
            groupBoxFunction.Name = "groupBoxFunction";
            groupBoxFunction.Size = new Size(250, 125);
            groupBoxFunction.TabIndex = 2;
            groupBoxFunction.TabStop = false;
            groupBoxFunction.Text = "Выбор функции";
            // 
            // rbExp
            // 
            rbExp.AutoSize = true;
            rbExp.Location = new Point(8, 86);
            rbExp.Name = "rbExp";
            rbExp.Size = new Size(95, 24);
            rbExp.TabIndex = 2;
            rbExp.TabStop = true;
            rbExp.Text = "f(x) = e^x";
            rbExp.UseVisualStyleBackColor = true;
            // 
            // rbSqr
            // 
            rbSqr.AutoSize = true;
            rbSqr.Location = new Point(8, 56);
            rbSqr.Name = "rbSqr";
            rbSqr.Size = new Size(95, 24);
            rbSqr.TabIndex = 1;
            rbSqr.TabStop = true;
            rbSqr.Text = "f(x) = x^2";
            rbSqr.UseVisualStyleBackColor = true;
            // 
            // rbCos
            // 
            rbCos.AutoSize = true;
            rbCos.Location = new Point(8, 26);
            rbCos.Name = "rbCos";
            rbCos.Size = new Size(109, 24);
            rbCos.TabIndex = 0;
            rbCos.TabStop = true;
            rbCos.Text = "f(x) = cos(x)";
            rbCos.UseVisualStyleBackColor = true;
            // 
            // txtY_B
            // 
            txtY_B.Location = new Point(27, 67);
            txtY_B.Name = "txtY_B";
            txtY_B.Size = new Size(125, 27);
            txtY_B.TabIndex = 1;
            txtY_B.Text = "Ввод Y";
            // 
            // txtX_B
            // 
            txtX_B.Location = new Point(27, 23);
            txtX_B.Name = "txtX_B";
            txtX_B.Size = new Size(125, 27);
            txtX_B.TabIndex = 0;
            txtX_B.Text = "Ввод X";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPageLinear.ResumeLayout(false);
            tabPageLinear.PerformLayout();
            tabPageBranching.ResumeLayout(false);
            tabPageBranching.PerformLayout();
            groupBoxFunction.ResumeLayout(false);
            groupBoxFunction.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPageLinear;
        private TabPage tabPageBranching;
        private Button btnCalculateLinear;
        private TextBox txtZ_L;
        private TextBox txtY_L;
        private TextBox txtX_L;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtResult_L;
        private GroupBox groupBoxFunction;
        private TextBox txtY_B;
        private TextBox txtX_B;
        private Button btnCalculateBranching;
        private RadioButton rbExp;
        private RadioButton rbSqr;
        private RadioButton rbCos;
        private TextBox txtResult_B;

    }
}
