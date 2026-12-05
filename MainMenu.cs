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
                int day = i + 1;
                Label new_label = new Label();
                new_label.Font = new Font("PT Serif", 16.2f);
                new_label.Text = "Day " + day.ToString();
                new_label.AutoSize = true;

                if (File.Exists(@"Days\Day" + day.ToString() + ".cs"))
                {
                    new_label.ForeColor = Color.Lime;
                    new_label.Tag = "Day" + day.ToString();
                    new_label.Click += new EventHandler(day_clicked);
                }
                else
                {
                    new_label.ForeColor = Color.DarkOliveGreen;
                }

                int collumn = i / 6;
                int row = i < 6 ? i : i - 6;
                menu_table.Controls.Add(new_label, collumn, row);
            }
        }

        private void day_clicked(object sender, EventArgs e)
        {
            Label label = sender as Label;
            Form form = Activator.CreateInstance(Type.GetType("AdventOfCode2026.Days." + label.Tag.ToString())) as Form;

            if (form != null)
            {
                
                Program.main_form.loadform(form);
            }
        }
    }
}
