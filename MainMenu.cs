using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdventOfCode2026
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < 12; i++)
            {
                Label new_label = new Label();
                new_label.Font = new Font("PT Serif", 16.2f);
                new_label.ForeColor = Color.Lime;
                new_label.Text = "Day " + i.ToString();
                menu_table.Controls.Add(new_label, 0, 0);
            }
        }

        public void day_clicked(object sender, EventArgs e, int day)
        {

        }
    }
}
