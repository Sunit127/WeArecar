using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace WeAreCarsRental
{
    public partial class MainBookingForm : Form
    {
        private TextBox txtFirstName, txtSurname, txtAddress, txtAge, txtDays;
        private CheckBox chkLicense, chkUnlimitedMileage, chkBreakdownCover;
        private ComboBox cmbCarType, cmbFuelType;
        private Button btnSubmit, btnReset, btnViewBookings;
        private ListBox lstRentedCars;
        private Label lblTotalBookings;
        private ToolTip toolTip;

        private void MainBookingForm_Load(object sender, EventArgs e)
        {

        }

        public MainBookingForm()
        {
            InitializeComponent();
            this.Text = "WeAreCars - Car Rental Booking System";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            toolTip = new ToolTip();
            SetupUI();
            LoadBookings();
        }

        private void SetupUI()
        {
            // Header Panel
            Panel headerPanel = new Panel
            {
                BackColor = Color.FromArgb(41, 128, 185),
                Dock = DockStyle.Top,
                Height = 70
            };

            Label headerLabel = new Label
            {
                Text = "Car Rental Booking System",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(600, 50),
                Location = new Point(20, 10),
                TextAlign = ContentAlignment.MiddleLeft
            };
            headerPanel.Controls.Add(headerLabel);

            // LEFT PANEL - Rented Cars List
            Panel leftPanel = new Panel
            {
                Location = new Point(20, 90),
                Size = new Size(350, 550),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblRentedCarsTitle = new Label
            {
                Text = "Current Rentals",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };

            lblTotalBookings = new Label
            {
                Text = "Total Bookings: 0",
                Font = new Font("Segoe UI", 10),
                Location = new Point(10, 40),
                AutoSize = true,
                ForeColor = Color.FromArgb(39, 174, 96)
            };

            lstRentedCars = new ListBox
            {
                Location = new Point(10, 70),
                Size = new Size(330, 430),
                Font = new Font("Consolas", 9)
            };

            btnViewBookings = new Button
            {
                Text = "Refresh List",
                Location = new Point(10, 510),
                Size = new Size(330, 30),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnViewBookings.FlatAppearance.BorderSize = 0;
            btnViewBookings.Click += BtnViewBookings_Click;

            leftPanel.Controls.AddRange(new Control[] { lblRentedCarsTitle, lblTotalBookings, lstRentedCars, btnViewBookings });

            // RIGHT PANEL - Booking Form
            Panel rightPanel = new Panel
            {
                Location = new Point(390, 90),
                Size = new Size(580, 550),
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };

            // Customer Information
            Label lblCustomerInfo = new Label
            {
                Text = "Customer Information",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(15, 15),
                AutoSize = true,
                ForeColor = Color.FromArgb(41, 128, 185)
            };

            Label lblFirstName = new Label { Text = "First Name:*", Location = new Point(15, 50), AutoSize = true };
            txtFirstName = new TextBox { Location = new Point(15, 72), Size = new Size(250, 25) };
            toolTip.SetToolTip(txtFirstName, "Enter customer's first name");

            Label lblSurname = new Label { Text = "Surname:*", Location = new Point(290, 50), AutoSize = true };
            txtSurname = new TextBox { Location = new Point(290, 72), Size = new Size(250, 25) };
            toolTip.SetToolTip(txtSurname, "Enter customer's surname");

            Label lblAddress = new Label { Text = "Address:*", Location = new Point(15, 105), AutoSize = true };
            txtAddress = new TextBox { Location = new Point(15, 127), Size = new Size(525, 25) };
            toolTip.SetToolTip(txtAddress, "Enter customer's full address");

            Label lblAge = new Label { Text = "Age:*", Location = new Point(15, 160), AutoSize = true };
            txtAge = new TextBox { Location = new Point(15, 182), Size = new Size(100, 25) };
            toolTip.SetToolTip(txtAge, "Customer must be 18 or older");

            chkLicense = new CheckBox
            {
                Text = "Valid Driving License*",
                Location = new Point(140, 182),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            toolTip.SetToolTip(chkLicense, "Customer must have a valid driving license to proceed");

            // Rental Details
            Label lblRentalDetails = new Label
            {
                Text = "Rental Details",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(15, 220),
                AutoSize = true,
                ForeColor = Color.FromArgb(41, 128, 185)
            };

            Label lblDays = new Label { Text = "Number of Days:* (1-28)", Location = new Point(15, 255), AutoSize = true };
            txtDays = new TextBox { Location = new Point(15, 277), Size = new Size(100, 25) };
            toolTip.SetToolTip(txtDays, "Enter number of rental days (between 1 and 28)");

            Label lblDayInfo = new Label
            {
                Text = "£25 per day",
                Location = new Point(125, 280),
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8)
            };

            Label lblCarType = new Label { Text = "Car Type:*", Location = new Point(15, 310), AutoSize = true };
            cmbCarType = new ComboBox
            {
                Location = new Point(15, 332),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCarType.Items.AddRange(new object[] { "City car", "Family car", "Sports car", "SUV" });
            toolTip.SetToolTip(cmbCarType, "City car (£0), Family car (+£50), Sports car (+£75), SUV (+£65)");

            Label lblFuelType = new Label { Text = "Fuel Type:*", Location = new Point(290, 310), AutoSize = true };
            cmbFuelType = new ComboBox
            {
                Location = new Point(290, 332),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFuelType.Items.AddRange(new object[] { "Petrol", "Diesel", "Hybrid", "Full electric" });
            toolTip.SetToolTip(cmbFuelType, "Petrol (£0), Diesel (£0), Hybrid (+£30), Full electric (+£50)");

            // Optional Extras
            Label lblExtras = new Label
            {
                Text = "Optional Extras",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(15, 375),
                AutoSize = true,
                ForeColor = Color.FromArgb(41, 128, 185)
            };

            chkUnlimitedMileage = new CheckBox
            {
                Text = "Unlimited Mileage (+£10 per day)",
                Location = new Point(15, 410),
                AutoSize = true
            };
            toolTip.SetToolTip(chkUnlimitedMileage, "Add unlimited mileage for £10 per day");

            chkBreakdownCover = new CheckBox
            {
                Text = "Breakdown Cover (+£2 per day)",
                Location = new Point(15, 440),
                AutoSize = true
            };
            toolTip.SetToolTip(chkBreakdownCover, "Add breakdown cover for £2 per day");

            // Buttons
            btnSubmit = new Button
            {
                Text = "Process Booking",
                Location = new Point(15, 485),
                Size = new Size(250, 40),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Click += BtnSubmit_Click;

            btnReset = new Button
            {
                Text = "Reset Form",
                Location = new Point(290, 485),
                Size = new Size(250, 40),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Click += BtnReset_Click;

            rightPanel.Controls.AddRange(new Control[]
            {
                lblCustomerInfo, lblFirstName, txtFirstName, lblSurname, txtSurname,
                lblAddress, txtAddress, lblAge, txtAge, chkLicense,
                lblRentalDetails, lblDays, txtDays, lblDayInfo, lblCarType, cmbCarType,
                lblFuelType, cmbFuelType, lblExtras, chkUnlimitedMileage, chkBreakdownCover,
                btnSubmit, btnReset
            });

            this.Controls.Add(headerPanel);
            this.Controls.Add(leftPanel);
            this.Controls.Add(rightPanel);
        }

        private bool ValidateForm()
        {
            // First Name validation
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter customer's first name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }

            // Surname validation
            if (string.IsNullOrWhiteSpace(txtSurname.Text))
            {
                MessageBox.Show("Please enter customer's surname.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSurname.Focus();
                return false;
            }

            // Address validation
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please enter customer's address.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return false;
            }

            // Age validation
            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Please enter a valid age.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return false;
            }

            if (age < 18)
            {
                MessageBox.Show("Customer must be at least 18 years old to rent a car.",
                    "Age Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return false;
            }

            if (age > 120)
            {
                MessageBox.Show("Please enter a valid age.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return false;
            }

            // Driving license validation
            if (!chkLicense.Checked)
            {
                MessageBox.Show("Customer must have a valid driving license to proceed with the booking.",
                    "License Required", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Number of days validation
            if (!int.TryParse(txtDays.Text, out int days))
            {
                MessageBox.Show("Please enter a valid number of days.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDays.Focus();
                return false;
            }

            if (days < 1 || days > 28)
            {
                MessageBox.Show("Number of rental days must be between 1 and 28.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDays.Focus();
                return false;
            }

            // Car type validation
            if (cmbCarType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a car type.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCarType.Focus();
                return false;
            }

            // Fuel type validation
            if (cmbFuelType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a fuel type.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbFuelType.Focus();
                return false;
            }

            return true;
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            // Create booking object
            CarBooking booking = new CarBooking
            {
                CustomerFirstName = txtFirstName.Text.Trim(),
                CustomerSurname = txtSurname.Text.Trim(),
                CustomerAddress = txtAddress.Text.Trim(),
                CustomerAge = int.Parse(txtAge.Text),
                HasValidLicense = chkLicense.Checked,
                NumberOfDays = int.Parse(txtDays.Text),
                CarType = cmbCarType.SelectedItem.ToString(),
                FuelType = cmbFuelType.SelectedItem.ToString(),
                UnlimitedMileage = chkUnlimitedMileage.Checked,
                BreakdownCover = chkBreakdownCover.Checked
            };

            booking.CalculateTotalPrice();

            // Show summary form
            SummaryForm summaryForm = new SummaryForm(booking);
            DialogResult result = summaryForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                BookingManager.AddBooking(booking);
                MessageBox.Show("Booking confirmed successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
                LoadBookings();
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to reset the form?",
                "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ResetForm();
            }
        }

        private void ResetForm()
        {
            txtFirstName.Clear();
            txtSurname.Clear();
            txtAddress.Clear();
            txtAge.Clear();
            txtDays.Clear();
            chkLicense.Checked = false;
            cmbCarType.SelectedIndex = -1;
            cmbFuelType.SelectedIndex = -1;
            chkUnlimitedMileage.Checked = false;
            chkBreakdownCover.Checked = false;
            txtFirstName.Focus();
        }

        private void BtnViewBookings_Click(object sender, EventArgs e)
        {
            LoadBookings();
        }

        private void LoadBookings()
        {
            lstRentedCars.Items.Clear();
            lblTotalBookings.Text = $"Total Bookings: {BookingManager.GetTotalBookings()}";

            if (BookingManager.AllBookings.Count == 0)
            {
                lstRentedCars.Items.Add("No bookings yet.");
                return;
            }

            foreach (var booking in BookingManager.AllBookings)
            {
                string bookingInfo = $"{booking.CustomerFirstName} {booking.CustomerSurname} | " +
                                   $"{booking.CarType} | {booking.NumberOfDays} days | " +
                                   $"£{booking.TotalPrice:F2}";
                lstRentedCars.Items.Add(bookingInfo);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainBookingForm
            // 
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Name = "MainBookingForm";
            this.Load += new System.EventHandler(this.MainBookingForm_Load);
            this.ResumeLayout(false);

        }
    }
}