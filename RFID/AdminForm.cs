using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//=====================================//
// Made by Hitrex (github.com/zHitrex) //
//=====================================//

namespace RFID
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            DatabaseProcessor.FillDGV(customers_dgv, "Customers");
        }
        private void Main_tabControl_Selected(object sender, TabControlEventArgs e)
        {
            if (Main_tabControl.SelectedTab == customers_TabPage)
            {
                DatabaseProcessor.FillDGV(customers_dgv, "Customers");
            }
            else if (Main_tabControl.SelectedTab == subs_TabPage)
            {
                DatabaseProcessor.FillDGV(subs_dgv, "Subscription");
            }
            else if (Main_tabControl.SelectedTab == log_TabPage)
            {
                DatabaseProcessor.FillDGV(log_dgv, "Log");
            }
        }

        private void log_dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (log_dgv.Columns[e.ColumnIndex].Name == "ActionColLog" && e.Value != null)
            {
                string stringValue = e.Value.ToString();

                if (stringValue == "0")
                {
                    e.Value = "Odchod"; // Text, který se zobrazí
                    e.FormattingApplied = true; // Říkáme gridu: "Hotovo, tohle jsem naformátoval"
                }
                else if (stringValue == "1")
                {
                    e.Value = "Vstup";
                    e.FormattingApplied = true;
                }
                else if (stringValue == "2")
                {
                    e.Value = "Platba";
                    e.FormattingApplied = true;
                }
                else if (stringValue == "3")
                {
                    e.Value = "Otevření admin panelu";
                    e.FormattingApplied = true;
                }
                else if (stringValue == "4")
                {
                    e.Value = "Zavření admin panelu";
                    e.FormattingApplied = true;
                }
            }
        }
    }
}
