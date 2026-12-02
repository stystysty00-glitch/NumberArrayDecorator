namespace NumberArrayDecoratorApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpArraySource;
        private System.Windows.Forms.Label lblManual;
        private System.Windows.Forms.TextBox txtManualInput;
        private System.Windows.Forms.Button btnApplyManual;
        private System.Windows.Forms.Label lblRandomCount;
        private System.Windows.Forms.NumericUpDown numRandomCount;
        private System.Windows.Forms.Button btnGenerateRandom;

        private System.Windows.Forms.GroupBox grpDecorators;
        private System.Windows.Forms.CheckBox chkSorted;
        private System.Windows.Forms.CheckBox chkIndexed;
        private System.Windows.Forms.CheckBox chkStatistics;
        private System.Windows.Forms.CheckBox chkConsoleDisplay;
        private System.Windows.Forms.CheckBox chkVisualDisplay;
        private System.Windows.Forms.Button btnRunDisplay;

        private System.Windows.Forms.GroupBox grpChain;
        private System.Windows.Forms.TextBox txtChainFormula;

        private System.Windows.Forms.GroupBox grpVisualArea;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.ListBox lstVisualItems;
        private System.Windows.Forms.Label lblTextTitle;
        private System.Windows.Forms.TextBox txtVisualResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpArraySource = new System.Windows.Forms.GroupBox();
            this.lblManual = new System.Windows.Forms.Label();
            this.txtManualInput = new System.Windows.Forms.TextBox();
            this.btnApplyManual = new System.Windows.Forms.Button();
            this.lblRandomCount = new System.Windows.Forms.Label();
            this.numRandomCount = new System.Windows.Forms.NumericUpDown();
            this.btnGenerateRandom = new System.Windows.Forms.Button();

            this.grpDecorators = new System.Windows.Forms.GroupBox();
            this.chkSorted = new System.Windows.Forms.CheckBox();
            this.chkIndexed = new System.Windows.Forms.CheckBox();
            this.chkStatistics = new System.Windows.Forms.CheckBox();
            this.chkConsoleDisplay = new System.Windows.Forms.CheckBox();
            this.chkVisualDisplay = new System.Windows.Forms.CheckBox();
            this.btnRunDisplay = new System.Windows.Forms.Button();

            this.grpChain = new System.Windows.Forms.GroupBox();
            this.txtChainFormula = new System.Windows.Forms.TextBox();

            this.grpVisualArea = new System.Windows.Forms.GroupBox();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.lstVisualItems = new System.Windows.Forms.ListBox();
            this.lblTextTitle = new System.Windows.Forms.Label();
            this.txtVisualResult = new System.Windows.Forms.TextBox();

            this.grpArraySource.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRandomCount)).BeginInit();
            this.grpDecorators.SuspendLayout();
            this.grpChain.SuspendLayout();
            this.grpVisualArea.SuspendLayout();
            this.SuspendLayout();

            // grpArraySource
            this.grpArraySource.Controls.Add(this.btnGenerateRandom);
            this.grpArraySource.Controls.Add(this.numRandomCount);
            this.grpArraySource.Controls.Add(this.lblRandomCount);
            this.grpArraySource.Controls.Add(this.btnApplyManual);
            this.grpArraySource.Controls.Add(this.txtManualInput);
            this.grpArraySource.Controls.Add(this.lblManual);
            this.grpArraySource.Location = new System.Drawing.Point(12, 12);
            this.grpArraySource.Size = new System.Drawing.Size(320, 205);
            this.grpArraySource.TabIndex = 0;
            this.grpArraySource.TabStop = false;
            this.grpArraySource.Text = "1. Базовий об'єкт «Масив чисел» (NumberArray)";

            // lblManual
            this.lblManual.AutoSize = true;
            this.lblManual.Location = new System.Drawing.Point(14, 26);
            this.lblManual.Size = new System.Drawing.Size(185, 15);
            this.lblManual.Text = "Числа масиву (через кому/пробіл):";

            // txtManualInput
            this.txtManualInput.Location = new System.Drawing.Point(14, 46);
            this.txtManualInput.Size = new System.Drawing.Size(290, 23);
            this.txtManualInput.TabIndex = 0;

            // btnApplyManual
            this.btnApplyManual.Location = new System.Drawing.Point(14, 76);
            this.btnApplyManual.Size = new System.Drawing.Size(290, 30);
            this.btnApplyManual.TabIndex = 1;
            this.btnApplyManual.Text = "Застосувати введений масив";
            this.btnApplyManual.UseVisualStyleBackColor = true;
            this.btnApplyManual.Click += new System.EventHandler(this.btnApplyManual_Click);

            // lblRandomCount
            this.lblRandomCount.AutoSize = true;
            this.lblRandomCount.Location = new System.Drawing.Point(14, 126);
            this.lblRandomCount.Size = new System.Drawing.Size(172, 15);
            this.lblRandomCount.Text = "Кількість випадкових елементів:";

            // numRandomCount
            this.numRandomCount.Location = new System.Drawing.Point(214, 123);
            this.numRandomCount.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numRandomCount.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.numRandomCount.Size = new System.Drawing.Size(90, 23);
            this.numRandomCount.TabIndex = 2;
            this.numRandomCount.Value = new decimal(new int[] { 8, 0, 0, 0 });

            // btnGenerateRandom
            this.btnGenerateRandom.Location = new System.Drawing.Point(14, 156);
            this.btnGenerateRandom.Size = new System.Drawing.Size(290, 32);
            this.btnGenerateRandom.TabIndex = 3;
            this.btnGenerateRandom.Text = "Згенерувати випадковий масив";
            this.btnGenerateRandom.UseVisualStyleBackColor = true;
            this.btnGenerateRandom.Click += new System.EventHandler(this.btnGenerateRandom_Click);

            // grpDecorators
            this.grpDecorators.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)));
            this.grpDecorators.Controls.Add(this.btnRunDisplay);
            this.grpDecorators.Controls.Add(this.chkVisualDisplay);
            this.grpDecorators.Controls.Add(this.chkConsoleDisplay);
            this.grpDecorators.Controls.Add(this.chkStatistics);
            this.grpDecorators.Controls.Add(this.chkIndexed);
            this.grpDecorators.Controls.Add(this.chkSorted);
            this.grpDecorators.Location = new System.Drawing.Point(12, 225);
            this.grpDecorators.Size = new System.Drawing.Size(320, 333);
            this.grpDecorators.TabIndex = 1;
            this.grpDecorators.TabStop = false;
            this.grpDecorators.Text = "2. Набір обгорток патерну Декоратор";

            // chkSorted
            this.chkSorted.AutoSize = true;
            this.chkSorted.Location = new System.Drawing.Point(16, 30);
            this.chkSorted.Size = new System.Drawing.Size(262, 19);
            this.chkSorted.TabIndex = 0;
            this.chkSorted.Text = "SortedArrayDecorator (сортування масиву)";
            this.chkSorted.UseVisualStyleBackColor = true;
            this.chkSorted.CheckedChanged += new System.EventHandler(this.chkDecorator_CheckedChanged);

            // chkIndexed
            this.chkIndexed.AutoSize = true;
            this.chkIndexed.Checked = true;
            this.chkIndexed.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIndexed.Location = new System.Drawing.Point(16, 62);
            this.chkIndexed.Size = new System.Drawing.Size(278, 19);
            this.chkIndexed.TabIndex = 1;
            this.chkIndexed.Text = "IndexedViewDecorator (індекси та діаграма)";
            this.chkIndexed.UseVisualStyleBackColor = true;
            this.chkIndexed.CheckedChanged += new System.EventHandler(this.chkDecorator_CheckedChanged);

            // chkStatistics
            this.chkStatistics.AutoSize = true;
            this.chkStatistics.Checked = true;
            this.chkStatistics.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkStatistics.Location = new System.Drawing.Point(16, 94);
            this.chkStatistics.Size = new System.Drawing.Size(284, 19);
            this.chkStatistics.TabIndex = 2;
            this.chkStatistics.Text = "StatisticsDecorator (сума, середнє, мін, макс)";
            this.chkStatistics.UseVisualStyleBackColor = true;
            this.chkStatistics.CheckedChanged += new System.EventHandler(this.chkDecorator_CheckedChanged);

            // chkConsoleDisplay
            this.chkConsoleDisplay.AutoSize = true;
            this.chkConsoleDisplay.Checked = true;
            this.chkConsoleDisplay.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkConsoleDisplay.Location = new System.Drawing.Point(16, 136);
            this.chkConsoleDisplay.Size = new System.Drawing.Size(272, 19);
            this.chkConsoleDisplay.TabIndex = 3;
            this.chkConsoleDisplay.Text = "ConsoleDisplayDecorator (вивід у консоль)";
            this.chkConsoleDisplay.UseVisualStyleBackColor = true;
            this.chkConsoleDisplay.CheckedChanged += new System.EventHandler(this.chkDecorator_CheckedChanged);

            // chkVisualDisplay
            this.chkVisualDisplay.AutoSize = true;
            this.chkVisualDisplay.Checked = true;
            this.chkVisualDisplay.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkVisualDisplay.Location = new System.Drawing.Point(16, 168);
            this.chkVisualDisplay.Size = new System.Drawing.Size(268, 19);
            this.chkVisualDisplay.TabIndex = 4;
            this.chkVisualDisplay.Text = "VisualDisplayDecorator (вивід у цю форму)";
            this.chkVisualDisplay.UseVisualStyleBackColor = true;
            this.chkVisualDisplay.CheckedChanged += new System.EventHandler(this.chkDecorator_CheckedChanged);

            // btnRunDisplay
            this.btnRunDisplay.Location = new System.Drawing.Point(14, 214);
            this.btnRunDisplay.Size = new System.Drawing.Size(290, 38);
            this.btnRunDisplay.TabIndex = 5;
            this.btnRunDisplay.Text = "Викликати Display() повторно";
            this.btnRunDisplay.UseVisualStyleBackColor = true;
            this.btnRunDisplay.Click += new System.EventHandler(this.btnRunDisplay_Click);

            // grpChain
            this.grpChain.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpChain.Controls.Add(this.txtChainFormula);
            this.grpChain.Location = new System.Drawing.Point(340, 12);
            this.grpChain.Size = new System.Drawing.Size(638, 72);
            this.grpChain.TabIndex = 2;
            this.grpChain.TabStop = false;
            this.grpChain.Text = "Поточна структура вкладених об'єктів (Component -> Decorators)";

            // txtChainFormula
            this.txtChainFormula.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtChainFormula.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtChainFormula.Location = new System.Drawing.Point(14, 26);
            this.txtChainFormula.ReadOnly = true;
            this.txtChainFormula.Size = new System.Drawing.Size(610, 22);
            this.txtChainFormula.TabIndex = 0;

            // grpVisualArea
            this.grpVisualArea.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpVisualArea.Controls.Add(this.txtVisualResult);
            this.grpVisualArea.Controls.Add(this.lblTextTitle);
            this.grpVisualArea.Controls.Add(this.lstVisualItems);
            this.grpVisualArea.Controls.Add(this.lblListTitle);
            this.grpVisualArea.Location = new System.Drawing.Point(340, 92);
            this.grpVisualArea.Size = new System.Drawing.Size(638, 466);
            this.grpVisualArea.TabIndex = 3;
            this.grpVisualArea.TabStop = false;
            this.grpVisualArea.Text = "Відображення даних у візуальному застосунку (VisualDisplayDecorator)";

            // lblListTitle
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Location = new System.Drawing.Point(14, 24);
            this.lblListTitle.Size = new System.Drawing.Size(172, 15);
            this.lblListTitle.Text = "Список елементів GetNumbers():";

            // lstVisualItems
            this.lstVisualItems.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)));
            this.lstVisualItems.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstVisualItems.FormattingEnabled = true;
            this.lstVisualItems.ItemHeight = 14;
            this.lstVisualItems.Location = new System.Drawing.Point(14, 44);
            this.lstVisualItems.Size = new System.Drawing.Size(185, 408);
            this.lstVisualItems.TabIndex = 0;

            // lblTextTitle
            this.lblTextTitle.AutoSize = true;
            this.lblTextTitle.Location = new System.Drawing.Point(212, 24);
            this.lblTextTitle.Size = new System.Drawing.Size(218, 15);
            this.lblTextTitle.Text = "Форматований результат Display():";

            // txtVisualResult
            this.txtVisualResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVisualResult.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtVisualResult.Location = new System.Drawing.Point(212, 44);
            this.txtVisualResult.Multiline = true;
            this.txtVisualResult.ReadOnly = true;
            this.txtVisualResult.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtVisualResult.Size = new System.Drawing.Size(412, 408);
            this.txtVisualResult.TabIndex = 1;
            this.txtVisualResult.WordWrap = false;

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(990, 570);
            this.Controls.Add(this.grpVisualArea);
            this.Controls.Add(this.grpChain);
            this.Controls.Add(this.grpDecorators);
            this.Controls.Add(this.grpArraySource);
            this.MinimumSize = new System.Drawing.Size(960, 580);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Декоратор для класу «Масив чисел» (вивід у консоль та візуальну форму)";

            this.grpArraySource.ResumeLayout(false);
            this.grpArraySource.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRandomCount)).EndInit();
            this.grpDecorators.ResumeLayout(false);
            this.grpDecorators.PerformLayout();
            this.grpChain.ResumeLayout(false);
            this.grpChain.PerformLayout();
            this.grpVisualArea.ResumeLayout(false);
            this.grpVisualArea.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
