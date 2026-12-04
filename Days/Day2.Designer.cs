namespace AdventOfCode2026.Days
{
    partial class Day2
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
            this.output_list = new System.Windows.Forms.RichTextBox();
            this.final_distance_box = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.max_distance_box = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("PT Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.Lime;
            this.label1.Location = new System.Drawing.Point(213, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(300, 43);
            this.label1.TabIndex = 6;
            this.label1.Text = "Day 2: Train Travel";
            // 
            // output_list
            // 
            this.output_list.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.output_list.Font = new System.Drawing.Font("PT Serif", 16.15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.output_list.ForeColor = System.Drawing.Color.Lime;
            this.output_list.Location = new System.Drawing.Point(12, 68);
            this.output_list.Name = "output_list";
            this.output_list.ReadOnly = true;
            this.output_list.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.output_list.Size = new System.Drawing.Size(702, 327);
            this.output_list.TabIndex = 7;
            this.output_list.Text = "540\n167\n250\n317\n936\n734\n201\n912\n590\n518\n865\n215\n522\n907\n747\n189\n487\n467\n777\n571\n4" +
    "44\n830\n828\n560";
            // 
            // final_distance_box
            // 
            this.final_distance_box.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.final_distance_box.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.final_distance_box.Font = new System.Drawing.Font("PT Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.final_distance_box.ForeColor = System.Drawing.Color.Lime;
            this.final_distance_box.Location = new System.Drawing.Point(216, 412);
            this.final_distance_box.Name = "final_distance_box";
            this.final_distance_box.ReadOnly = true;
            this.final_distance_box.Size = new System.Drawing.Size(136, 36);
            this.final_distance_box.TabIndex = 15;
            this.final_distance_box.Text = "234";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("PT Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.ForeColor = System.Drawing.Color.Lime;
            this.label4.Location = new System.Drawing.Point(12, 411);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(198, 37);
            this.label4.TabIndex = 14;
            this.label4.Text = "Final distance:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // max_distance_box
            // 
            this.max_distance_box.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.max_distance_box.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.max_distance_box.Font = new System.Drawing.Font("PT Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.max_distance_box.ForeColor = System.Drawing.Color.Lime;
            this.max_distance_box.Location = new System.Drawing.Point(562, 412);
            this.max_distance_box.Name = "max_distance_box";
            this.max_distance_box.ReadOnly = true;
            this.max_distance_box.Size = new System.Drawing.Size(136, 36);
            this.max_distance_box.TabIndex = 17;
            this.max_distance_box.Text = "234";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("PT Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.Lime;
            this.label2.Location = new System.Drawing.Point(367, 411);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(189, 37);
            this.label2.TabIndex = 16;
            this.label2.Text = "Max distance:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // Day2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(726, 480);
            this.Controls.Add(this.max_distance_box);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.final_distance_box);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.output_list);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Day2";
            this.Text = "Day2";
            this.Load += new System.EventHandler(this.Day2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox output_list;
        private System.Windows.Forms.TextBox final_distance_box;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox max_distance_box;
        private System.Windows.Forms.Label label2;
    }
}