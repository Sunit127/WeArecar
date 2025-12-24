using System;
using System.Drawing;
using System.Windows.Forms;

namespace WeAreCarsRental
{
    public partial class LoginForm : Form
    {
        private const string VALID_USERNAME = "sta001";
        private const string VALID_PASSWORD = "givemethekeys123";
        private int loginAttempts = 0;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;

        public LoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(550, 550);
            this.Text = "WeAreCars - Staff Login";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            SetupUI();
        }

        private void SetupUI()
        {
            // Header Panel
            Panel topPanel = new Panel
            {
                BackColor = Color.FromArgb(41, 128, 185),
                Dock = DockStyle.Top,
                Height = 100
            };

            Label titleLabel = new Label
            {
                Text = "WeAreCars",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(500, 40),
                Location = new Point(25, 15),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitleLabel = new Label
            {
                Text = "Staff Login Portal",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(236, 240, 241),
                AutoSize = false,
                Size = new Size(500, 25),
                Location = new Point(25, 55),
                TextAlign = ContentAlignment.MiddleLeft
            };

            topPanel.Controls.Add(titleLabel);
            topPanel.Controls.Add(subtitleLabel);

            // Instructions Panel
            Panel instructionsPanel = new Panel
            {
                Location = new Point(25, 120),
                Size = new Size(490, 140),
                BackColor = Color.FromArgb(236, 240, 241),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label instructionsTitle = new Label
            {
                Text = "📋 System Instructions",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                AutoSize = false,
                Size = new Size(470, 25),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label instructionsText = new Label
            {
                Text = "• Login with your staff credentials\n" +
                       "• Enter customer details carefully in the booking form\n" +
                       "• Select appropriate car type and fuel options\n" +
                       "• Review the booking summary before confirming\n" +
                       "• View all bookings in the main dashboard",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = false,
                Size = new Size(470, 100),
                Location = new Point(10, 40),
                TextAlign = ContentAlignment.TopLeft
            };

            instructionsPanel.Controls.Add(instructionsTitle);
            instructionsPanel.Controls.Add(instructionsText);

            // Login Credentials Section
            Label lblUsername = new Label
            {
                Text = "Username:",
                Font = new Font("Segoe UI", 11),
                Location = new Point(50, 280),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(50, 305),
                Size = new Size(440, 30)
            };
            txtUsername.Enter += (s, e) => lblError.Text = "";

            Label lblPassword = new Label
            {
                Text = "Password:",
                Font = new Font("Segoe UI", 11),
                Location = new Point(50, 345),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(50, 370),
                Size = new Size(440, 30),
                PasswordChar = '•',
                UseSystemPasswordChar = true
            };
            txtPassword.Enter += (s, e) => lblError.Text = "";
            txtPassword.KeyPress += TxtPassword_KeyPress;

            // Login Button
            btnLogin = new Button
            {
                Text = "Login",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(50, 420),
                Size = new Size(440, 40),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // Error Label
            lblError = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Red,
                Location = new Point(50, 470),
                AutoSize = false,
                Size = new Size(440, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Default Credentials Info
            Label credentialsInfo = new Label
            {
                Text = "Default - Username: sta001 | Password: givemethekeys123",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(50, 495),
                AutoSize = false,
                Size = new Size(440, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Add all controls
            this.Controls.Add(topPanel);
            this.Controls.Add(instructionsPanel);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lblError);
            this.Controls.Add(credentialsInfo);
        }

        private void TxtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnLogin_Click(sender, e);
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter both username and password";
                return;
            }

            if (username == VALID_USERNAME && password == VALID_PASSWORD)
            {
                MessageBox.Show("Login successful! Welcome to WeAreCars.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                MainBookingForm mainForm = new MainBookingForm();
                mainForm.ShowDialog();
                this.Close();
            }
            else
            {
                loginAttempts++;
                lblError.Text = $"Invalid credentials. Attempts: {loginAttempts}";
                txtPassword.Clear();
                txtPassword.Focus();

                if (loginAttempts >= 3)
                {
                    MessageBox.Show("Too many failed login attempts. Please contact administrator.",
                        "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Application.Exit();
                }
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(550, 550);
            this.Name = "LoginForm";
            this.ResumeLayout(false);
        }
    }
}