namespace AdventOfCode2026
{
    partial class Main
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
            this.title_label = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.main_panel = new System.Windows.Forms.Panel();
            this.button_back = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // title_label
            // 
            this.title_label.AutoSize = true;
            this.title_label.Font = new System.Drawing.Font("PT Serif", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title_label.ForeColor = System.Drawing.Color.Lime;
            this.title_label.Location = new System.Drawing.Point(227, 32);
            this.title_label.Name = "title_label";
            this.title_label.Size = new System.Drawing.Size(346, 62);
            this.title_label.TabIndex = 0;
            this.title_label.Text = "Advent of Code";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("PT Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label13.ForeColor = System.Drawing.Color.Lime;
            this.label13.Location = new System.Drawing.Point(20, 602);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(292, 43);
            this.label13.TabIndex = 3;
            this.label13.Text = "By MeadowsSlayer";
            // 
            // main_panel
            // 
            this.main_panel.Location = new System.Drawing.Point(28, 110);
            this.main_panel.Name = "main_panel";
            this.main_panel.Size = new System.Drawing.Size(744, 480);
            this.main_panel.TabIndex = 4;
            // 
            // button_back
            // 
            this.button_back.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_back.Font = new System.Drawing.Font("PT Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_back.ForeColor = System.Drawing.Color.Lime;
            this.button_back.Location = new System.Drawing.Point(588, 602);
            this.button_back.Name = "button_back";
            this.button_back.Size = new System.Drawing.Size(184, 45);
            this.button_back.TabIndex = 5;
            this.button_back.Text = "Back";
            this.button_back.UseVisualStyleBackColor = false;
            this.button_back.Click += new System.EventHandler(this.button_back_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(800, 659);
            this.Controls.Add(this.button_back);
            this.Controls.Add(this.main_panel);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.title_label);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Main";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Main_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label title_label;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel main_panel;
        private System.Windows.Forms.Button button_back;
    }
}

