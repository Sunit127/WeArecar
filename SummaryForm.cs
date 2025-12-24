using System;
using System.Drawing;
using System.Windows.Forms;

namespace WeAreCarsRental
{
    public partial class SummaryForm : Form
    {
        private CarBooking booking;

        public SummaryForm(CarBooking bookingData)
        {
            this.booking = bookingData;
            InitializeComponent();
            this.Text = "Booking Summary";
            this.Size = new Size(600, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            SetupUI();
        }

        private void SetupUI()
        {
            // Header
            Panel headerPanel = new Panel
            {
                BackColor = Color.FromArgb(41, 128, 185),
                Dock = DockStyle.Top,
                Height = 60
            };

            Label headerLabel = new Label
            {
                Text = "Booking Summary",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(560, 50),
                Location = new Point(20, 5),
                TextAlign = ContentAlignment.MiddleLeft
            };
            headerPanel.Controls.Add(headerLabel);

            // Summary Panel
            Panel summaryPanel = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(540, 430),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            int yPos = 15;

            // Customer Information Section
            Label lblCustomerSection = CreateSectionLabel("Customer Information", yPos);
            summaryPanel.Controls.Add(lblCustomerSection);
            yPos += 30;

            AddInfoRow(summaryPanel, "Name:", $"{booking.CustomerFirstName} {booking.CustomerSurname}", yPos);
            yPos += 25;
            AddInfoRow(summaryPanel, "Address:", booking.CustomerAddress, yPos);
            yPos += 25;
            AddInfoRow(summaryPanel, "Age:", booking.CustomerAge.ToString(), yPos);
            yPos += 25;
            AddInfoRow(summaryPanel, "Valid License:", booking.HasValidLicense ? "Yes ✓" : "No ✗", yPos);
            yPos += 40;

            // Rental Details Section
            Label lblRentalSection = CreateSectionLabel("Rental Details", yPos);
            summaryPanel.Controls.Add(lblRentalSection);
            yPos += 30;

            AddInfoRow(summaryPanel, "Number of Days:", booking.NumberOfDays.ToString(), yPos);
            yPos += 25;
            AddInfoRow(summaryPanel, "Car Type:", booking.CarType, yPos);
            yPos += 25;
            AddInfoRow(summaryPanel, "Fuel Type:", booking.FuelType, yPos);
            yPos += 40;

            // Optional Extras Section
            Label lblExtrasSection = CreateSectionLabel("Optional Extras", yPos);
            summaryPanel.Controls.Add(lblExtrasSection);
            yPos += 30;

            AddInfoRow(summaryPanel, "Unlimited Mileage:", booking.UnlimitedMileage ? "Yes ✓" : "No", yPos);
            yPos += 25;
            AddInfoRow(summaryPanel, "Breakdown Cover:", booking.BreakdownCover ? "Yes ✓" : "No", yPos);
            yPos += 40;

            // Price Breakdown Section
            Label lblPriceSection = CreateSectionLabel("Price Breakdown", yPos);
            summaryPanel.Controls.Add(lblPriceSection);
            yPos += 30;

            decimal basePrice = booking.NumberOfDays * 25m;
            AddInfoRow(summaryPanel, "Base Price:", $"£{basePrice:F2} ({booking.NumberOfDays} days × £25)", yPos);
            yPos += 25;

            decimal carTypeExtra = GetCarTypeExtra(booking.CarType);
            if (carTypeExtra > 0)
            {
                AddInfoRow(summaryPanel, "Car Type Extra:", $"£{carTypeExtra:F2}", yPos);
                yPos += 25;
            }

            decimal fuelTypeExtra = GetFuelTypeExtra(booking.FuelType);
            if (fuelTypeExtra > 0)
            {
                AddInfoRow(summaryPanel, "Fuel Type Extra:", $"£{fuelTypeExtra:F2}", yPos);
                yPos += 25;
            }

            if (booking.UnlimitedMileage)
            {
                decimal mileageExtra = booking.NumberOfDays * 10m;
                AddInfoRow(summaryPanel, "Unlimited Mileage:", $"£{mileageExtra:F2} ({booking.NumberOfDays} days × £10)", yPos);
                yPos += 25;
            }

            if (booking.BreakdownCover)
            {
                decimal breakdownExtra = booking.NumberOfDays * 2m;
                AddInfoRow(summaryPanel, "Breakdown Cover:", $"£{breakdownExtra:F2} ({booking.NumberOfDays} days × £2)", yPos);
                yPos += 25;
            }

            // Total Price (highlighted)
            Panel totalPanel = new Panel
            {
                Location = new Point(15, yPos + 10),
                Size = new Size(510, 50),
                BackColor = Color.FromArgb(39, 174, 96)
            };

            Label lblTotal = new Label
            {
                Text = "TOTAL PRICE:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 12),
                AutoSize = true
            };

            Label lblTotalAmount = new Label
            {
                Text = $"£{booking.TotalPrice:F2}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(380, 10),
                AutoSize = true
            };

            totalPanel.Controls.Add(lblTotal);
            totalPanel.Controls.Add(lblTotalAmount);
            summaryPanel.Controls.Add(totalPanel);

            // Buttons
            Button btnConfirm = new Button
            {
                Text = "Confirm Booking",
                Location = new Point(20, 530),
                Size = new Size(250, 45),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += BtnConfirm_Click;

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(310, 530),
                Size = new Size(250, 45),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.Add(headerPanel);
            this.Controls.Add(summaryPanel);
            this.Controls.Add(btnConfirm);
            this.Controls.Add(btnCancel);
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;

            // Show invoice after confirmation
            InvoiceForm invoice = new InvoiceForm(booking);
            invoice.ShowDialog();

            this.Close();
        }

        private Label CreateSectionLabel(string text, int yPos)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(15, yPos),
                AutoSize = true,
                ForeColor = Color.FromArgb(41, 128, 185)
            };
        }

        private void AddInfoRow(Panel panel, string label, string value, int yPos)
        {
            Label lblLabel = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, yPos),
                AutoSize = true
            };

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 10),
                Location = new Point(250, yPos),
                AutoSize = true
            };

            panel.Controls.Add(lblLabel);
            panel.Controls.Add(lblValue);
        }

        private decimal GetCarTypeExtra(string carType)
        {
            switch (carType)
            {
                case "Family car": return 50m;
                case "Sports car": return 75m;
                case "SUV": return 65m;
                default: return 0m;
            }
        }

        private decimal GetFuelTypeExtra(string fuelType)
        {
            switch (fuelType)
            {
                case "Hybrid": return 30m;
                case "Full electric": return 50m;
                default: return 0m;
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // SummaryForm
            // 
            this.ClientSize = new System.Drawing.Size(600, 650);
            this.Name = "SummaryForm";
            this.Load += new System.EventHandler(this.SummaryForm_Load);
            this.ResumeLayout(false);

        }

        private void SummaryForm_Load(object sender, EventArgs e)
        {

        }
    }
}