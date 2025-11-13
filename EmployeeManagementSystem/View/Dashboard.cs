using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class Dashboard : UserControl
    {
        public Dashboard()
        {
            InitializeComponent();
            RefreshData();
        }

        public void RefreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)RefreshData);
                return;
            }

            displayTE();
            displayAE();
            displayIE();
        }

        public void displayTE()
        {
            List<EmployeeData> employees = EmployeeData.LoadFromJson();
            int count = employees.Count;
            dashboard_TE.Text = count.ToString();
        }

        public void displayAE()
        {
            List<EmployeeData> employees = EmployeeData.LoadFromJson();
            int activeCount = 0;

            for (int i = 0; i < employees.Count; i++)
            {
                string empID = employees[i].EmployeeID;
                List<Attendance> records = Attendance.GetAttendanceByEmployee(empID);

                if (records.Count > 0)
                {
                    // Lấy bản ghi mới nhất của nhân viên này
                    Attendance latestRecord = records[records.Count - 1];

                    // Nếu bản ghi mới nhất là "CheckIn" và trong ngày hôm nay
                    if (latestRecord.Action == "CheckIn" && latestRecord.Date == DateTime.Now.ToString("yyyy-MM-dd"))
                    {
                        // Kiểm tra xem có CheckOut trong ngày chưa
                        bool hasCheckOutToday = false;

                        for (int j = 0; j < records.Count; j++)
                        {
                            if (records[j].Action == "CheckOut" && records[j].Date == DateTime.Now.ToString("yyyy-MM-dd"))
                            {
                                hasCheckOutToday = true;
                                break;
                            }
                        }
                        // Nếu chưa CheckOut trong ngày → nhân viên đang Active
                        if (!hasCheckOutToday)
                        {
                            activeCount++;
                        }
                    }
                }
            }

            dashboard_AE.Text = activeCount.ToString();
        }

        public void displayIE()
        {
            int totalEmployees = int.Parse(dashboard_TE.Text);
            int activeEmployees = int.Parse(dashboard_AE.Text);
            int inactiveCount = totalEmployees - activeEmployees;

            dashboard_IE.Text = inactiveCount.ToString();
        }
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dashboard_TE_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}

