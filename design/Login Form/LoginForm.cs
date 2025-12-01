using design;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace AttendanceTracker
{
    public partial class LoginForm : Form
    {
        private Panel shadow;

        public LoginForm()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            this.Load += LoginForm_Load;
            this.Resize += LoginForm_Resize;

            btnLogin.Click += BtnLogin_Click;
            lblRegister.Click += LblRegister_Click;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            LoginFormStyler.PaintGradientBackground(this, e);
            base.OnPaint(e);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Setup design once
            LoginFormStyler.SetupStaticUI(
                btnLogin,
                lblRegister,
                panelUser,
                panelPass
            );

            // Placeholders
            LoginFormStyler.SetPlaceholder(txtID, "ID");
            LoginFormStyler.SetPlaceholder(txtPassword, "Password", isPassword: true);

            ApplyUI();
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = LoginFormStyler.ApplyRuntimeTweaks(
                this,
                pnlCard,
                shadow,
                lblTitle,
                panelUser,
                panelPass,
                btnLogin,
                lblRegister,
                txtID,
                txtPassword,
                ForgotPasswordlbl
            );
        }

        // PURE LOGIC (later DB check)
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;database=student_login_system;uid=root;pwd=marcus;";
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT 1 
                         FROM login_info 
                         WHERE Id = @Id AND Password = @Password
                         LIMIT 1;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", txtID.Text);
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                    var result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        DashboardForm d = new DashboardForm(txtID.Text);
                        d.Show();

                    }
                    else
                    {
                        MessageBox.Show("Wrong email or password.");
                    }
                }
            }
        }

        private void LblRegister_Click(object sender, EventArgs e)
        {
            RegisterForm reg = new RegisterForm();
            reg.FormClosed += (s, args) => this.Show();
            reg.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

        }

        private void ForgotPasswordlbl_Click(object sender, EventArgs e)
        {
            EmailVerificationForm form = new EmailVerificationForm();
            form.Show();
            this.Hide();
        }

        private void LoginForm_Load_1(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {

        }
    }
}