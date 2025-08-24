using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace Attendance_Monitoring_System
{
    public partial class UserControlRegister : UserControl
    {
        public UserControlRegister()
        {
            InitializeComponent();
        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_MouseHover(object sender, EventArgs e)
        {
            toolTip.SetToolTip(pbSearchEmp, "Search");
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void tpEmp_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void UserControlRegister_Load(object sender, EventArgs e)
        {
            dgvDept.DataSource = MySQL.Pull("SELECT * FROM lasam_attendance.departments;");
            dgvReg.DataSource = MySQL.Pull("SELECT * FROM lasam_attendance.employees;");
        }
    }
}
