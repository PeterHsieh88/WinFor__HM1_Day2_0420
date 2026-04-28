namespace 計算一年內的周六與周日_3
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
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(183, 107);
            label3.Name = "label3";
            label3.Size = new Size(64, 23);
            label3.TabIndex = 9;
            label3.Tag = "";
            label3.Text = "西元年";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(343, 323);
            label2.Name = "label2";
            label2.Size = new Size(20, 23);
            label2.TabIndex = 8;
            label2.Tag = "";
            label2.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(343, 279);
            label1.Name = "label1";
            label1.Size = new Size(20, 23);
            label1.TabIndex = 7;
            label1.Text = "0";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(243, 104);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(375, 30);
            textBox1.TabIndex = 6;
            // 
            // button1
            // 
            button1.Location = new Point(291, 174);
            button1.Name = "button1";
            button1.Size = new Size(266, 34);
            button1.TabIndex = 5;
            button1.Text = "計算";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBox1;
        private Button button1;
    }
}
