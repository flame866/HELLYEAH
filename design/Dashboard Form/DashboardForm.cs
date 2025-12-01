using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace AttendanceTracker
{
    public partial class DashboardForm : Form
    {
        private Panel shadow;
        private string currentUserId;

        public DashboardForm(string userId)
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            currentUserId = userId;

            this.Load += DashboardForm_Load;
            this.Resize += DashboardForm_Resize;

            btnAttendance.Click += BtnAttendance_Click;
            btnReports.Click += BtnReports_Click;
            btnUsers.Click += BtnUsers_Click;
            btnLogout.Click += BtnLogout_Click;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            DashboardFormStyler.PaintGradientBackground(this, e);
            base.OnPaint(e);
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            DashboardFormStyler.SetupStaticUI(
                btnAttendance, btnReports, btnUsers, btnLogout
            );

           
           
            string connectionString = "server=localhost;database=student_login_system;uid=root;pwd=marcus;";
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT FirstName FROM student_info WHERE Id = @currentUserId";


                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@currentUserId", currentUserId);

                    var result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        lblWelcome.Text = $"Welcome, {result}!";
                        ApplyUI();


                    }
                    else
                    {
                        MessageBox.Show("Wrong email or password.");
                    }
                }
            }
        }

        private void DashboardForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = DashboardFormStyler.ApplyRuntimeTweaks(
                this, pnlCard, shadow, lblWelcome, lblSub
            );
        }

        // ---- Navigation (hook your real forms later) ----

        private void BtnAttendance_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Attendance form will open here.");
            // Example later:
            // new AttendanceForm(currentUserId).Show();
            // this.Hide();
        }

        private void BtnReports_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Reports form will open here.");
            // new ReportsForm().Show();
        }

        private void BtnUsers_Click(object sender, EventArgs e)
        {
            MessageBox.Show("User Management form will open here.");
            // new UserManagementForm().Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close(); // go back to login because login was hidden
        }

        private void DashboardForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
