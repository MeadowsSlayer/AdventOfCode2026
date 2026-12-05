using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdventOfCode2026.Days
{
    public partial class Day1 : Form
    {
        List<string> numbers = new List<string>();
        Dictionary<string, int> num_count_dict = new Dictionary<string, int>();
        int common_answer = 1;
        int uncommon_answer = 1;

        public Day1()
        {
            InitializeComponent();
        }

        private void Day1_Load(object sender, EventArgs e)
        {
            load_input();
            gather_num_count_dict();
            calculate_common_answer();
            calculate_uncommon_answer();
        }

        public void load_input()
        {
            input_list.Clear();
            var file_read = File.ReadAllLines(@"Inputs\Day1Input.txt");
            numbers = new List<string>(file_read);

            for (int i = 0; i < numbers.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(input_list.Text))
                {
                    input_list.AppendText("\r\n" + numbers[i]);
                }
                else
                {
                    input_list.AppendText(numbers[i]);
                }
            }
        }

        public void calculate_common_answer()
        {
            common_numbers_box.Clear();

            for (int i = 0; i < 3; i++)
            {
                string next_max_num = num_count_dict.Aggregate((x, y) => x.Value > y.Value ? x : y).Key;
                if (!string.IsNullOrWhiteSpace(common_numbers_box.Text))
                {
                    common_numbers_box.AppendText("\r\n" + next_max_num);
                }
                else
                {
                    common_numbers_box.AppendText(next_max_num);
                }
                num_count_dict.Remove(next_max_num);
                common_answer *= Int32.Parse(next_max_num);
            }

            multiplication_common.Text = common_answer.ToString();
        }

        public void calculate_uncommon_answer()
        {
            uncommon_numbers_box.Clear();

            for (int i = 0; i < 3; i++)
            {
                string next_min_num = num_count_dict.Aggregate((x, y) => x.Value < y.Value ? x : y).Key;
                if (!string.IsNullOrWhiteSpace(uncommon_numbers_box.Text))
                {
                    uncommon_numbers_box.AppendText("\r\n" + next_min_num);
                }
                else
                {
                    uncommon_numbers_box.AppendText(next_min_num);
                }
                num_count_dict.Remove(next_min_num);
                uncommon_answer *= Int32.Parse(next_min_num);
            }

            multiplication_uncommon.Text = uncommon_answer.ToString();
        }

        public void gather_num_count_dict()
        {
            for (int i = 0; i < numbers.Count; i++)
            {
                if (num_count_dict.ContainsKey(numbers[i]))
                {
                    num_count_dict[numbers[i]]++;
                }
                else
                {
                    num_count_dict.Add(numbers[i], 1);
                }
            }

            foreach (string key in num_count_dict.Keys)
            {
                Debug.WriteLine($"{key} : {num_count_dict[key]}");
            }
        }
    }
}
