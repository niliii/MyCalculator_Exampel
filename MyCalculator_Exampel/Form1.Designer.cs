namespace MyCalculator_Exampel
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TXTNumber = new System.Windows.Forms.NumericUpDown();
            this.TXTNumber2 = new System.Windows.Forms.NumericUpDown();
            this.Plus = new System.Windows.Forms.Button();
            this.M = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.TXTNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TXTNumber2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(292, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "عدد اول: ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(292, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "عدد دوم: ";
            // 
            // TXTNumber
            // 
            this.TXTNumber.Location = new System.Drawing.Point(12, 19);
            this.TXTNumber.Name = "TXTNumber";
            this.TXTNumber.Size = new System.Drawing.Size(274, 23);
            this.TXTNumber.TabIndex = 2;
            // 
            // TXTNumber2
            // 
            this.TXTNumber2.Location = new System.Drawing.Point(12, 83);
            this.TXTNumber2.Name = "TXTNumber2";
            this.TXTNumber2.Size = new System.Drawing.Size(274, 23);
            this.TXTNumber2.TabIndex = 3;
            // 
            // Plus
            // 
            this.Plus.Location = new System.Drawing.Point(12, 125);
            this.Plus.Name = "Plus";
            this.Plus.Size = new System.Drawing.Size(56, 32);
            this.Plus.TabIndex = 4;
            this.Plus.Text = "+";
            this.Plus.UseVisualStyleBackColor = true;
            // 
            // M
            // 
            this.M.Location = new System.Drawing.Point(93, 125);
            this.M.Name = "M";
            this.M.Size = new System.Drawing.Size(56, 32);
            this.M.TabIndex = 5;
            this.M.Text = "-";
            this.M.UseVisualStyleBackColor = true;
            this.M.Click += new System.EventHandler(this.M_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(174, 125);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(56, 32);
            this.button3.TabIndex = 6;
            this.button3.Text = "*";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(255, 125);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(56, 32);
            this.button1.TabIndex = 7;
            this.button1.Text = "/";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(355, 490);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.M);
            this.Controls.Add(this.Plus);
            this.Controls.Add(this.TXTNumber2);
            this.Controls.Add(this.TXTNumber);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ماشین حساب من";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.TXTNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TXTNumber2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown TXTNumber;
        private System.Windows.Forms.NumericUpDown TXTNumber2;
        private System.Windows.Forms.Button Plus;
        private System.Windows.Forms.Button M;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button1;
    }
}

