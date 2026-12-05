using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdventOfCode2026.Days
{
    public partial class Day3 : Form
    {
        List<char[]> forest_map = new List<char[]>();
        int squares_num = 0;
        int rotated_squares_num = 0;

        public Day3()
        {
            InitializeComponent();
        }

        private void Day3_Load(object sender, EventArgs e)
        {
            forest_mapping();
            looking_for_squares();
            looking_for_squares_rotated();

            squares_num_label.Text = squares_num.ToString();
            rotated_squares_label.Text = rotated_squares_num.ToString();
            summ_label.Text = (squares_num + rotated_squares_num).ToString();
        }

        public void forest_mapping()
        {
            input_list.Clear();
            string[] file_read = File.ReadAllLines(@"Inputs\Day3Input.txt");

            foreach (string line in file_read)
            {
                if (!string.IsNullOrWhiteSpace(input_list.Text))
                {
                    input_list.AppendText("\r\n" + line);
                }
                else
                {
                    input_list.AppendText(line);
                }
                forest_map.Add(line.ToCharArray());
            }
        }
        public void looking_for_squares()
        {
            for (int i = 0; i < forest_map.Count; i++)
            {
                for (int j = 0; j < forest_map[i].Length; j++)
                {
                    if (forest_map[i][j].ToString() == "#")
                    {
                        for (int k = 1; k < forest_map[i].Length - j; k++)
                        {
                            if (forest_map.Count <= i + k)
                            {
                                continue;
                            }
                            else
                            {
                                bool top_right = forest_map[i][j + k].ToString() == "#";
                                bool btm_left  = forest_map[i + k][j].ToString() == "#";
                                bool btm_right = forest_map[i + k][j + k].ToString() == "#";
                                if (top_right && btm_left && btm_right)
                                {
                                    squares_num++;
                                }
                            }
                        }
                    }
                }
            }
        }
        public void looking_for_squares_rotated()
        {
            for (int i = 0; i < forest_map.Count; i++)
            {
                for (int j = 0; j < forest_map[i].Length; j++)
                {
                    if (forest_map[i][j].ToString() == "#")
                    {
                        for (int k = 1; k < forest_map[i].Length - j; k++)
                        {
                            if (forest_map.Count <= i + k)
                            {
                                continue;
                            }
                            else
                            {
                                for (int c = 1; c < forest_map.Count - i - k; c++)
                                {
                                    if (forest_map.Count <= i + k + c || forest_map[i].Length <= j + k || j + k + c < 0 || j - c < 0)
                                    {
                                        continue;
                                    }
                                    bool top_right = forest_map[i + c][j + k].ToString() == "#";
                                    bool btm_left = forest_map[i + k][j - c].ToString() == "#";
                                    bool btm_right = forest_map[i + k + c][j + k - c].ToString() == "#";
                                    if (top_right && btm_left && btm_right)
                                    {
                                        rotated_squares_num++;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
