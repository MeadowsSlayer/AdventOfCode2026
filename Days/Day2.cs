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
    public partial class Day2 : Form
    {
        int final_distance = 0;
        int max_distance = 0;
        string path = "roygbv";

        public Day2()
        {
            InitializeComponent();
        }

        private void Day2_Load(object sender, EventArgs e)
        {
            travel();
            travel_max();

            final_distance_box.Text = final_distance.ToString();
            max_distance_box.Text = max_distance.ToString();
        }

        public void travel()
        {
            output_list.Clear();
            string file_read = File.ReadAllText(@"Inputs\Day2Input.txt");
            var command_arr = file_read.ToCharArray();
            char previous_stop = 'r';

            foreach (char next_stop in command_arr)
            {
                if (next_stop == command_arr.Last())
                {
                    output_list.AppendText("\r\nFINISH");
                    break;
                }
                string distance_text = calculate_distance(previous_stop, next_stop);
                int distance_num     = distance_text.Length - 1;
                string output_text   = $"robot traveled path '{distance_text}' distance {distance_num} to next waypoint";
                final_distance      += distance_num;
                previous_stop        = next_stop;

                if (!string.IsNullOrWhiteSpace(output_list.Text))
                {
                    output_list.AppendText("\r\n" + output_text);
                }
                else
                {
                    output_list.AppendText(output_text);
                }
            }
        }
        public void travel_max()
        {
            string file_read = File.ReadAllText(@"Inputs\Day2Input.txt");
            var command_arr = file_read.ToCharArray();
            Dictionary<char, int> commands_dict = new Dictionary<char, int>();
            char previous_stop = 'r';

            foreach (char next_stop in command_arr)
            {
                if (next_stop == command_arr.Last())
                {
                    break;
                }

                if (commands_dict.ContainsKey(next_stop))
                {
                    commands_dict[next_stop]++;
                }
                else
                {
                    commands_dict.Add(next_stop, 1);
                }
            }

            while (commands_dict.Count != 0)
            {
                Dictionary<char, int> distance_dict = new Dictionary<char, int>();
                foreach (char command in commands_dict.Keys)
                {
                    distance_dict.Add(command, calculate_distance(previous_stop, command).Length - 1);
                }
                char longest_path = distance_dict.Aggregate((x, y) => x.Value > y.Value ? x : y).Key;
                max_distance     += distance_dict[longest_path] + 6 * (commands_dict[longest_path] - 1);
                previous_stop     = longest_path;
                commands_dict.Remove(longest_path);
            }
        }
        public string calculate_distance(char from, char to)
        {
            string distance = path.Split(from)[1];
            if (distance.Contains(to))
            {
                distance = distance.Split(to)[0];
            }
            else
            {
                distance += path.Split(to)[0];
            }
            return from.ToString() + distance + to.ToString();
        }
    }
}
