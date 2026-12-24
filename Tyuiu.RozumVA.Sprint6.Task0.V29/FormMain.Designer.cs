namespace Tyuiu.RozumVA.Sprint6.Task0.V29
{
    partial class FormMain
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

        private void InitializeComponent()
        {
            textBoxResult = new TextBox();
            buttonDone = new Button();
            SuspendLayout();
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(24, 24);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(200, 27);
            textBoxResult.TabIndex = 0;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(24, 67);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(200, 34);
            buttonDone.TabIndex = 1;
            buttonDone.Text = "Вычислить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(250, 130);
            Controls.Add(buttonDone);
            Controls.Add(textBoxResult);
            Name = "FormMain";
            Text = "Таск #0. Вариант 29. Розум В.А.";
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxResult;
        private Button buttonDone;
    }
}