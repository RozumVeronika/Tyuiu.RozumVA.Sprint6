using System.Reflection.Emit;

namespace Tyuiu.RozumVA.Sprint6.Task6.V19
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            pictureBox1 = new System.Windows.Forms.PictureBox();
            devlabel_TD = new System.Windows.Forms.Label();
            grouplabel_TD = new System.Windows.Forms.Label();
            info = new System.Windows.Forms.Label();
            buttonClose_TD = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            //
            // pictureBox1
            //
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new System.Drawing.Point(32, 32);
            pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(454, 361);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            //
            // devlabel_TD
            //
            devlabel_TD.AutoSize = true;
            devlabel_TD.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
            devlabel_TD.Location = new System.Drawing.Point(520, 32);
            devlabel_TD.Name = "devlabel_TD";
            devlabel_TD.Size = new System.Drawing.Size(242, 28);
            devlabel_TD.TabIndex = 1;
            devlabel_TD.Text = "Разработчик: Розум В.А.";
            //
            // grouplabel_TD
            //
            grouplabel_TD.AutoSize = true;
            grouplabel_TD.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            grouplabel_TD.Location = new System.Drawing.Point(520, 83);
            grouplabel_TD.Name = "grouplabel_TD";
            grouplabel_TD.Size = new System.Drawing.Size(197, 28);
            grouplabel_TD.TabIndex = 2;
            grouplabel_TD.Text = "Группа: ИСПб-26-1";
            //
            // info
            //
            info.AutoSize = true;
            info.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
            info.Location = new System.Drawing.Point(110, 375);
            info.Name = "info";
            info.Size = new System.Drawing.Size(1001, 32);
            info.TabIndex = 3;
            info.Text = "Тюменский индустриальный университете Институт математики и цифровых технологий";
            //
            // buttonClose_TD
            //
            buttonClose_TD.Location = new System.Drawing.Point(992, 411);
            buttonClose_TD.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            buttonClose_TD.Name = "buttonClose_TD";
            buttonClose_TD.Size = new System.Drawing.Size(144, 57);
            buttonClose_TD.TabIndex = 4;
            buttonClose_TD.Text = "OK";
            buttonClose_TD.UseVisualStyleBackColor = true;
            buttonClose_TD.Click += buttonClose_TD_Click;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
            label1.Location = new System.Drawing.Point(110, 411);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(376, 32);
            label1.TabIndex = 5;
            label1.Text = "Tyuiu.RozumVA.Sprint6.Task6.V19";
            //
            // FormAbout
            //
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.ActiveCaption;
            ClientSize = new System.Drawing.Size(1161, 481);
            Controls.Add(label1);
            Controls.Add(buttonClose_TD);
            Controls.Add(info);
            Controls.Add(grouplabel_TD);
            Controls.Add(devlabel_TD);
            Controls.Add(pictureBox1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "FormAbout";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "О программе";
            Load += FormAbout_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void FormAbout_Load(object sender, System.EventArgs e)
        {
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label devlabel_TD;
        private System.Windows.Forms.Label grouplabel_TD;
        private System.Windows.Forms.Label info;
        private System.Windows.Forms.Button buttonClose_TD;
        private System.Windows.Forms.Label label1;
    }
}