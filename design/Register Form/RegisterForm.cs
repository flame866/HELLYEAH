using design;
using System;
using System.Windows.Forms;

namespace AttendanceTracker
{

    public partial class RegisterForm : Form
    {
        private Panel shadow;

        public RegisterForm()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            this.Load += RegisterForm_Load;
            this.Resize += RegisterForm_Resize;

            btnRegister.Click += BtnRegister_Click;
            lblBackToLogin.Click += LblBackToLogin_Click;
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            RegisterFormStyler.PaintGradientBackground(this, e);
            base.OnPaint(e);
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            // Setup design once
            RegisterFormStyler.SetupStaticUI(
                btnRegister,
                lblBackToLogin,
                pnlFirstName, pnlLastName, pnlID, pnlContact,
                pnlAddress, pnlEmail, pnlPassword, pnlConfirmPassword
            );

            // Placeholders
            RegisterFormStyler.SetPlaceholder(txtFirstName, "First Name");
            RegisterFormStyler.SetPlaceholder(txtLastName, "Last Name");
            RegisterFormStyler.SetPlaceholder(txtID, "ID");
            RegisterFormStyler.SetPlaceholder(txtContact, "Contact Number");
            RegisterFormStyler.SetPlaceholder(txtAddress, "Address");
            RegisterFormStyler.SetPlaceholder(txtEmail, "Email");
            RegisterFormStyler.SetPlaceholder(txtPassword, "Password", isPassword: true);
            RegisterFormStyler.SetPlaceholder(txtConfirmPassword, "Confirm Password", isPassword: true);

            ApplyUI();
        }

        private void RegisterForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = RegisterFormStyler.ApplyRuntimeTweaks(
                this,
                pnlCard,
                shadow,
                lblTitle,
                btnRegister,
                lblBackToLogin,
                (txtFirstName, pnlFirstName),
                (txtLastName, pnlLastName),
                (txtID, pnlID),
                (txtContact, pnlContact),
                (txtAddress, pnlAddress),
                (txtEmail, pnlEmail),
                (txtPassword, pnlPassword),
                (txtConfirmPassword, pnlConfirmPassword)
            );
        }

        // PURE LOGIC (DB validation later)
        private void BtnRegister_Click(object sender, EventArgs e)
        {

        }

        private void LblBackToLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RegisterForm_Load_1(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click_1(object sender, EventArgs e)
        {
         
            
                string connectionString = "server=localhost;database=student_login_system;uid=root;pwd=marcus;";

                LoginRepository repo = new LoginRepository(connectionString);
                StudentRegistration info = new StudentRegistration(
                    int.Parse(txtID.Text),
                    txtEmail.Text,
                    txtPassword.Text
                );
                repo.InsertStudent(info);

                StudentRepository repo2 = new StudentRepository(connectionString);
                Student info2 = new Student(

                    txtFirstName.Text,
                    txtLastName.Text,
                    txtContact.Text,
                    txtAddress.Text
                );

                repo2.InsertStudentInfo(info.Id, info2);

                MessageBox.Show("Registration Successful!");
                LoginForm form = new LoginForm();
                form.Show();
                this.Hide();
          
        }
    }
}
