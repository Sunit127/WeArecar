using System;
using System.Drawing;
using System.Windows.Forms;

namespace WeAreCarsRental
{
    public partial class SplashScreen : Form
    {
        private System.Windows.Forms.Timer countdownTimer;
        private System.Windows.Forms.Timer carAnimationTimer;
        private int timeLeft = 5;
        private PictureBox carPictureBox;
        private int carX = -150;

        public SplashScreen()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.ClientSize = new Size(700, 450);
            this.Name = "SplashScreen";
            this.Text = "WeAreCars";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(41, 128, 185);

            this.Load += SplashScreen_Load;

            this.ResumeLayout(false);
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {
            SetupUI();
            StartTimers();
        }

        private void SetupUI()
        {
            // Main Title
            Label titleLabel = new Label
            {
                Text = "WeAreCars",
                Font = new Font("Segoe UI", 48, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(680, 80),
                Location = new Point(10, 100),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Subtitle
            Label subtitleLabel = new Label
            {
                Text = "Car Rental Management System",
                Font = new Font("Segoe UI", 18, FontStyle.Regular),
                ForeColor = Color.FromArgb(236, 240, 241),
                AutoSize = false,
                Size = new Size(680, 40),
                Location = new Point(10, 185),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Tagline / Welcome message
            Label taglineLabel = new Label
            {
                Text = "Your Trusted Car Rental Partner",
                Font = new Font("Segoe UI", 16, FontStyle.Italic),
                ForeColor = Color.FromArgb(189, 195, 199),
                AutoSize = false,
                Size = new Size(680, 40),
                Location = new Point(10, 235),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Car PictureBox
            carPictureBox = new PictureBox
            {
                Name = "carPictureBox",
                Size = new Size(150, 75),
                Location = new Point(carX, 330),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            // Load car image
            LoadCarImage();

            // Footer text
            Label footerLabel = new Label
            {
                Text = "© 2025 WeAreCars | Sunderland, UK",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(189, 195, 199),
                AutoSize = false,
                Size = new Size(680, 25),
                Location = new Point(10, 420),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Add all controls
            this.Controls.Add(titleLabel);
            this.Controls.Add(subtitleLabel);
            this.Controls.Add(taglineLabel);
            this.Controls.Add(carPictureBox);
            this.Controls.Add(footerLabel);

            // Bring to front
            titleLabel.BringToFront();
            subtitleLabel.BringToFront();
            taglineLabel.BringToFront();
            carPictureBox.BringToFront();
            footerLabel.BringToFront();
        }

        private void LoadCarImage()
        {
            try
            {
                string[] possiblePaths = {
                    @"C:\Users\sunit\OneDrive\Desktop\For C#\WeAreCarsRental\WeAreCarsRental\Images\car.png",
                    @"C:\Users\sunit\OneDrive\Desktop\For C#\WeAreCarsRental\WeAreCarsRental\Images\car.jpg",
                    @"C:\Users\sunit\OneDrive\Desktop\For C#\WeAreCarsRental\WeAreCarsRental\Images\car.jpeg"
                };

                try
                {
                    string projectDir = System.IO.Directory.GetParent(Application.StartupPath).Parent.FullName;
                    string[] relativePaths = {
                        System.IO.Path.Combine(projectDir, "Images", "car.png"),
                        System.IO.Path.Combine(projectDir, "Images", "car.jpg"),
                        System.IO.Path.Combine(projectDir, "Images", "car.jpeg")
                    };

                    string[] allPaths = new string[possiblePaths.Length + relativePaths.Length];
                    possiblePaths.CopyTo(allPaths, 0);
                    relativePaths.CopyTo(allPaths, possiblePaths.Length);
                    possiblePaths = allPaths;
                }
                catch { }

                bool imageLoaded = false;

                foreach (string path in possiblePaths)
                {
                    if (System.IO.File.Exists(path))
                    {
                        carPictureBox.Image = Image.FromFile(path);
                        imageLoaded = true;
                        break;
                    }
                }

                if (!imageLoaded)
                {
                    carPictureBox.Image = CreateCarImage();
                }
            }
            catch
            {
                carPictureBox.Image = CreateCarImage();
            }
        }

        private Image CreateCarImage()
        {
            Bitmap carBitmap = new Bitmap(150, 75);
            using (Graphics g = Graphics.FromImage(carBitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Scaled up car
                g.FillRectangle(new SolidBrush(Color.FromArgb(231, 76, 60)), 15, 25, 120, 30);
                g.FillRectangle(new SolidBrush(Color.FromArgb(192, 57, 43)), 40, 12, 70, 18);
                g.FillRectangle(Brushes.LightBlue, 45, 15, 25, 12);
                g.FillRectangle(Brushes.LightBlue, 80, 15, 25, 12);
                g.FillEllipse(Brushes.Black, 25, 45, 18, 18);
                g.FillEllipse(Brushes.Black, 105, 45, 18, 18);
                g.FillEllipse(Brushes.DarkGray, 29, 49, 10, 10);
                g.FillEllipse(Brushes.DarkGray, 109, 49, 10, 10);
                g.FillEllipse(Brushes.Yellow, 130, 30, 6, 6);
                g.FillEllipse(Brushes.Yellow, 130, 42, 6, 6);
            }
            return carBitmap;
        }

        private void StartTimers()
        {
            countdownTimer = new System.Windows.Forms.Timer();
            countdownTimer.Interval = 1000;
            countdownTimer.Tick += CountdownTimer_Tick;
            countdownTimer.Start();

            carAnimationTimer = new System.Windows.Forms.Timer();
            carAnimationTimer.Interval = 20;
            carAnimationTimer.Tick += CarAnimationTimer_Tick;
            carAnimationTimer.Start();
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;

            if (timeLeft <= 0)
            {
                countdownTimer.Stop();
                carAnimationTimer.Stop();
                this.Hide();
                LoginForm loginForm = new LoginForm();
                loginForm.ShowDialog();
                this.Close();
            }
        }

        private void CarAnimationTimer_Tick(object sender, EventArgs e)
        {
            carX += 6;

            if (carX > this.Width)
            {
                carX = -150;
            }

            if (carPictureBox != null)
            {
                carPictureBox.Location = new Point(carX, 330);
            }
        }
    }
}