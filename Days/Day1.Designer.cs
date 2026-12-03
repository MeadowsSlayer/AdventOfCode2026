namespace AdventOfCode2026.Days
{
    partial class Day1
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
            this.input_list = new System.Windows.Forms.RichTextBox();
            this.input_title = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.common_numbers_box = new System.Windows.Forms.RichTextBox();
            this.multiplication_common = new System.Windows.Forms.TextBox();
            this.multiplication_uncommon = new System.Windows.Forms.TextBox();
            this.uncommon_numbers_box = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // input_list
            // 
            this.input_list.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.input_list.Font = new System.Drawing.Font("PT Serif", 16.15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.input_list.ForeColor = System.Drawing.Color.Lime;
            this.input_list.Location = new System.Drawing.Point(41, 60);
            this.input_list.Name = "input_list";
            this.input_list.ReadOnly = true;
            this.input_list.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.input_list.Size = new System.Drawing.Size(178, 404);
            this.input_list.TabIndex = 0;
            this.input_list.Text = "540\n167\n250\n317\n936\n734\n201\n912\n590\n518\n865\n215\n522\n907\n747\n189\n487\n467\n777\n571\n4" +
    "44\n830\n828\n560";
            // 
            // input_title
            // 
            this.input_title.AutoSize = true;
            this.input_title.Font = new System.Drawing.Font("PT Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.input_title.ForeColor = System.Drawing.Color.Lime;
            this.input_title.Location = new System.Drawing.Point(12, 9);
            this.input_title.Name = "input_title";
            this.input_title.Size = new System.Drawing.Size(242, 43);
            this.input_title.TabIndex = 4;
            this.input_title.Text = "Input Numbers";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("PT Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.Lime;
            this.label1.Location = new System.Drawing.Point(437, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 43);
            this.label1.TabIndex = 5;
            this.label1.Text = "Output";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("PT Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.Lime;
            this.label2.Location = new System.Drawing.Point(286, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(192, 74);
            this.label2.TabIndex = 6;
            this.label2.Text = "Most common\r\nnumbers:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("PT Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.Color.Lime;
            this.label3.Location = new System.Drawing.Point(277, 214);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(201, 37);
            this.label3.TabIndex = 7;
            this.label3.Text = "Multiplication:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // common_numbers_box
            // 
            this.common_numbers_box.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.common_numbers_box.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.common_numbers_box.Font = new System.Drawing.Font("PT Serif", 16.15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.common_numbers_box.ForeColor = System.Drawing.Color.Lime;
            this.common_numbers_box.Location = new System.Drawing.Point(520, 68);
            this.common_numbers_box.Name = "common_numbers_box";
            this.common_numbers_box.ReadOnly = true;
            this.common_numbers_box.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.common_numbers_box.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.common_numbers_box.Size = new System.Drawing.Size(212, 114);
            this.common_numbers_box.TabIndex = 8;
            this.common_numbers_box.Text = "540\n167\n250";
            // 
            // multiplication_common
            // 
            this.multiplication_common.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.multiplication_common.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.multiplication_common.Font = new System.Drawing.Font("PT Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.multiplication_common.ForeColor = System.Drawing.Color.Lime;
            this.multiplication_common.Location = new System.Drawing.Point(520, 214);
            this.multiplication_common.Name = "multiplication_common";
            this.multiplication_common.ReadOnly = true;
            this.multiplication_common.Size = new System.Drawing.Size(212, 36);
            this.multiplication_common.TabIndex = 9;
            this.multiplication_common.Text = "234";
            // 
            // multiplication_uncommon
            // 
            this.multiplication_uncommon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.multiplication_uncommon.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.multiplication_uncommon.Font = new System.Drawing.Font("PT Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.multiplication_uncommon.ForeColor = System.Drawing.Color.Lime;
            this.multiplication_uncommon.Location = new System.Drawing.Point(520, 428);
            this.multiplication_uncommon.Name = "multiplication_uncommon";
            this.multiplication_uncommon.ReadOnly = true;
            this.multiplication_uncommon.Size = new System.Drawing.Size(212, 36);
            this.multiplication_uncommon.TabIndex = 13;
            this.multiplication_uncommon.Text = "234";
            // 
            // uncommon_numbers_box
            // 
            this.uncommon_numbers_box.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.uncommon_numbers_box.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.uncommon_numbers_box.Font = new System.Drawing.Font("PT Serif", 16.15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.uncommon_numbers_box.ForeColor = System.Drawing.Color.Lime;
            this.uncommon_numbers_box.Location = new System.Drawing.Point(520, 282);
            this.uncommon_numbers_box.Name = "uncommon_numbers_box";
            this.uncommon_numbers_box.ReadOnly = true;
            this.uncommon_numbers_box.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.uncommon_numbers_box.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.uncommon_numbers_box.Size = new System.Drawing.Size(212, 114);
            this.uncommon_numbers_box.TabIndex = 12;
            this.uncommon_numbers_box.Text = "540\n167\n250";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("PT Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.ForeColor = System.Drawing.Color.Lime;
            this.label4.Location = new System.Drawing.Point(277, 428);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(201, 37);
            this.label4.TabIndex = 11;
            this.label4.Text = "Multiplication:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("PT Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.ForeColor = System.Drawing.Color.Lime;
            this.label5.Location = new System.Drawing.Point(282, 303);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(196, 74);
            this.label5.TabIndex = 10;
            this.label5.Text = "Least common\r\nnumbers:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // Day1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(744, 480);
            this.Controls.Add(this.multiplication_uncommon);
            this.Controls.Add(this.uncommon_numbers_box);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.multiplication_common);
            this.Controls.Add(this.common_numbers_box);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.input_title);
            this.Controls.Add(this.input_list);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Day1";
            this.Text = "Day1";
            this.Load += new System.EventHandler(this.Day1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox input_list;
        private System.Windows.Forms.Label input_title;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RichTextBox common_numbers_box;
        private System.Windows.Forms.TextBox multiplication_common;
        private System.Windows.Forms.TextBox multiplication_uncommon;
        private System.Windows.Forms.RichTextBox uncommon_numbers_box;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}