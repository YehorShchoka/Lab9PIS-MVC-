namespace Lab9PIS_MVC_
{
    partial class Form1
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            textBoxTarget = new TextBox();
            textBoxDays = new TextBox();
            labelResult = new Label();
            btnCalculate = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // textBoxTarget
            // 
            textBoxTarget.Location = new Point(167, 55);
            textBoxTarget.Margin = new Padding(4, 5, 4, 5);
            textBoxTarget.Name = "textBoxTarget";
            textBoxTarget.Size = new Size(141, 31);
            textBoxTarget.TabIndex = 0;
            // 
            // textBoxDays
            // 
            textBoxDays.Location = new Point(167, 119);
            textBoxDays.Margin = new Padding(4, 5, 4, 5);
            textBoxDays.Name = "textBoxDays";
            textBoxDays.Size = new Size(141, 31);
            textBoxDays.TabIndex = 1;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelResult.Location = new Point(167, 252);
            labelResult.Margin = new Padding(4, 0, 4, 0);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(28, 32);
            labelResult.TabIndex = 2;
            labelResult.Text = "0";
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(165, 179);
            btnCalculate.Margin = new Padding(4, 5, 4, 5);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(143, 50);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Розрахувати";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 55);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(116, 25);
            label1.TabIndex = 4;
            label1.Text = "Ціль (кроки):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 122);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(52, 25);
            label2.TabIndex = 5;
            label2.Text = "Днів:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 258);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(93, 25);
            label3.TabIndex = 6;
            label3.Text = "Результат:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(406, 352);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCalculate);
            Controls.Add(labelResult);
            Controls.Add(textBoxDays);
            Controls.Add(textBoxTarget);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Fitness Calculator MVC";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxTarget;
        private TextBox textBoxDays;
        private Label labelResult;
        private Button btnCalculate;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
