namespace BasicCalculator
{
    partial class frmBasicCalculator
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
            this.txtb_num1 = new System.Windows.Forms.TextBox();
            this.txtb_num2 = new System.Windows.Forms.TextBox();
            this.cbOperator = new System.Windows.Forms.ComboBox();
            this.rtb_Total = new System.Windows.Forms.RichTextBox();
            this.btn_Compute = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(237, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Basic Calculator";
            // 
            // txtb_num1
            // 
            this.txtb_num1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.txtb_num1.Location = new System.Drawing.Point(36, 98);
            this.txtb_num1.Multiline = true;
            this.txtb_num1.Name = "txtb_num1";
            this.txtb_num1.Size = new System.Drawing.Size(343, 50);
            this.txtb_num1.TabIndex = 1;
            this.txtb_num1.Text = "0";
            this.txtb_num1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtb_num2
            // 
            this.txtb_num2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.txtb_num2.Location = new System.Drawing.Point(39, 235);
            this.txtb_num2.Multiline = true;
            this.txtb_num2.Name = "txtb_num2";
            this.txtb_num2.Size = new System.Drawing.Size(343, 50);
            this.txtb_num2.TabIndex = 2;
            this.txtb_num2.Text = "0";
            this.txtb_num2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // cbOperator
            // 
            this.cbOperator.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.cbOperator.FormattingEnabled = true;
            this.cbOperator.Location = new System.Drawing.Point(153, 175);
            this.cbOperator.Name = "cbOperator";
            this.cbOperator.Size = new System.Drawing.Size(96, 34);
            this.cbOperator.TabIndex = 3;
            // 
            // rtb_Total
            // 
            this.rtb_Total.BackColor = System.Drawing.Color.Black;
            this.rtb_Total.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.rtb_Total.ForeColor = System.Drawing.Color.LimeGreen;
            this.rtb_Total.Location = new System.Drawing.Point(39, 314);
            this.rtb_Total.Name = "rtb_Total";
            this.rtb_Total.Size = new System.Drawing.Size(343, 116);
            this.rtb_Total.TabIndex = 4;
            this.rtb_Total.Text = "Total:\n 0000\n";
            this.rtb_Total.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // btn_Compute
            // 
            this.btn_Compute.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.btn_Compute.Location = new System.Drawing.Point(129, 447);
            this.btn_Compute.Name = "btn_Compute";
            this.btn_Compute.Size = new System.Drawing.Size(151, 51);
            this.btn_Compute.TabIndex = 5;
            this.btn_Compute.Text = "Compute";
            this.btn_Compute.UseVisualStyleBackColor = true;
            this.btn_Compute.Click += new System.EventHandler(this.btn_Compute_Click);
            // 
            // frmBasicCalculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(420, 521);
            this.Controls.Add(this.btn_Compute);
            this.Controls.Add(this.rtb_Total);
            this.Controls.Add(this.cbOperator);
            this.Controls.Add(this.txtb_num2);
            this.Controls.Add(this.txtb_num1);
            this.Controls.Add(this.label1);
            this.Name = "frmBasicCalculator";
            this.Text = "frmBasicCalculator";
            this.Load += new System.EventHandler(this.frmBasicCalculator_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtb_num1;
        private System.Windows.Forms.TextBox txtb_num2;
        private System.Windows.Forms.ComboBox cbOperator;
        private System.Windows.Forms.RichTextBox rtb_Total;
        private System.Windows.Forms.Button btn_Compute;
    }
}

