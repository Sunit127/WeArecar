using System;
using System.Drawing;
using System.Windows.Forms;

namespace WeAreCarsRental
{
    public partial class InvoiceForm : Form
    {
        private CarBooking booking;
        private string invoiceNumber;

        public InvoiceForm(CarBooking bookingData)
        {
            this.booking = bookingData;
            this.invoiceNumber = GenerateInvoiceNumber();

            InitializeComponent();
            this.Text = "WeAreCars - Invoice";
            this.Size = new Size(620, 580);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            SetupUI();
        }

        private string GenerateInvoiceNumber()
        {
            return $"INV-{DateTime.Now:yyyyMMdd}-{BookingManager.GetTotalBookings():D4}";
        }

        private void SetupUI()
        {
            // Main Panel with border
            Panel mainPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(580, 490),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            // Header - Company Info
            Panel headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(580, 60),
                BackColor = Color.FromArgb(41, 128, 185)
            };

            Label companyName = new Label
            {
                Text = "WeAreCars - INVOICE",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 10),
                AutoSize = true
            };

            Label companyInfo = new Label
            {
                Text = "Sunderland, UK | Car Rental Services",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.White,
                Location = new Point(15, 38),
                AutoSize = true
            };

            headerPanel.Controls.Add(companyName);
            headerPanel.Controls.Add(companyInfo);

            // Invoice Details
            int yPos = 70;

            Label invoiceNum = new Label
            {
                Text = $"Invoice #: {invoiceNumber}",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(15, yPos),
                AutoSize = true
            };
            yPos += 20;

            Label invoiceDate = new Label
            {
                Text = $"Date: {booking.BookingDate:dd/MM/yyyy HH:mm}",
                Font = new Font("Segoe UI", 8),
                Location = new Point(15, yPos),
                AutoSize = true
            };
            yPos += 25;

            // Customer Information
            Panel customerPanel = new Panel
            {
                Location = new Point(15, yPos),
                Size = new Size(550, 65),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            Label customerTitle = new Label
            {
                Text = "CUSTOMER DETAILS",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Location = new Point(8, 6),
                AutoSize = true,
                ForeColor = Color.FromArgb(41, 128, 185)
            };

            Label customerInfo = new Label
            {
                Text = $"{booking.CustomerFirstName} {booking.CustomerSurname} | " +
                       $"Age: {booking.CustomerAge} | License: Valid ✓\n" +
                       $"{booking.CustomerAddress}",
                Font = new Font("Segoe UI", 8),
                Location = new Point(8, 22),
                Size = new Size(534, 38)
            };

            customerPanel.Controls.Add(customerTitle);
            customerPanel.Controls.Add(customerInfo);
            yPos += 75;

            // Bill Items Table Header
            Panel tableHeader = new Panel
            {
                Location = new Point(15, yPos),
                Size = new Size(550, 26),
                BackColor = Color.FromArgb(52, 73, 94)
            };

            AddHeaderLabel(tableHeader, "DESCRIPTION", 8);
            AddHeaderLabel(tableHeader, "QTY", 310);
            AddHeaderLabel(tableHeader, "RATE", 380);
            AddHeaderLabel(tableHeader, "AMOUNT", 460);
            yPos += 26;

            // Items Panel - Calculate dynamic height based on items
            int itemCount = 1; // Base rental
            if (GetCarTypeExtra(booking.CarType) > 0) itemCount++;
            if (GetFuelTypeExtra(booking.FuelType) > 0) itemCount++;
            if (booking.UnlimitedMileage) itemCount++;
            if (booking.BreakdownCover) itemCount++;

            int itemsPanelHeight = (itemCount * 22) + 10;

            Panel itemsPanel = new Panel
            {
                Location = new Point(15, yPos),
                Size = new Size(550, itemsPanelHeight),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            int itemY = 5;
            Color row1 = Color.White;
            Color row2 = Color.FromArgb(250, 250, 250);
            bool alternate = false;

            // Base Rental
            AddBillRow(itemsPanel, $"Rental - {booking.CarType}", booking.NumberOfDays.ToString(),
                "£25.00", $"£{booking.NumberOfDays * 25:F2}", itemY, alternate ? row2 : row1);
            itemY += 22;
            alternate = !alternate;

            // Car Type Extra
            decimal carExtra = GetCarTypeExtra(booking.CarType);
            if (carExtra > 0)
            {
                AddBillRow(itemsPanel, $"{booking.CarType} Fee", "1",
                    $"£{carExtra:F2}", $"£{carExtra:F2}", itemY, alternate ? row2 : row1);
                itemY += 22;
                alternate = !alternate;
            }

            // Fuel Type Extra
            decimal fuelExtra = GetFuelTypeExtra(booking.FuelType);
            if (fuelExtra > 0)
            {
                AddBillRow(itemsPanel, $"{booking.FuelType} Fee", "1",
                    $"£{fuelExtra:F2}", $"£{fuelExtra:F2}", itemY, alternate ? row2 : row1);
                itemY += 22;
                alternate = !alternate;
            }

            // Unlimited Mileage
            if (booking.UnlimitedMileage)
            {
                decimal mileageTotal = booking.NumberOfDays * 10m;
                AddBillRow(itemsPanel, "Unlimited Mileage", booking.NumberOfDays.ToString(),
                    "£10.00", $"£{mileageTotal:F2}", itemY, alternate ? row2 : row1);
                itemY += 22;
                alternate = !alternate;
            }

            // Breakdown Cover
            if (booking.BreakdownCover)
            {
                decimal breakdownTotal = booking.NumberOfDays * 2m;
                AddBillRow(itemsPanel, "Breakdown Cover", booking.NumberOfDays.ToString(),
                    "£2.00", $"£{breakdownTotal:F2}", itemY, alternate ? row2 : row1);
            }

            yPos += itemsPanelHeight + 5;

            // Total Panel
            Panel totalPanel = new Panel
            {
                Location = new Point(15, yPos),
                Size = new Size(550, 45),
                BackColor = Color.FromArgb(39, 174, 96)
            };

            Label totalLabel = new Label
            {
                Text = "TOTAL AMOUNT:",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(12, 11),
                AutoSize = true
            };

            Label totalAmount = new Label
            {
                Text = $"£{booking.TotalPrice:F2}",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(410, 9),
                AutoSize = true
            };

            totalPanel.Controls.Add(totalLabel);
            totalPanel.Controls.Add(totalAmount);
            yPos += 50;

            // Footer
            Label footerNote = new Label
            {
                Text = $"Rental: {booking.NumberOfDays} day(s) | Fuel: {booking.FuelType} | Thank you for choosing WeAreCars!",
                Font = new Font("Segoe UI", 7, FontStyle.Italic),
                Location = new Point(15, yPos),
                Size = new Size(550, 20),
                TextAlign = ContentAlignment.TopCenter,
                ForeColor = Color.Gray
            };

            // Add all to main panel
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Controls.Add(invoiceNum);
            mainPanel.Controls.Add(invoiceDate);
            mainPanel.Controls.Add(customerPanel);
            mainPanel.Controls.Add(tableHeader);
            mainPanel.Controls.Add(itemsPanel);
            mainPanel.Controls.Add(totalPanel);
            mainPanel.Controls.Add(footerNote);

            // Close Button
            Button btnClose = new Button
            {
                Text = "Close",
                Location = new Point(235, 510),
                Size = new Size(120, 32),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(mainPanel);
            this.Controls.Add(btnClose);
        }

        private void AddHeaderLabel(Panel panel, string text, int x)
        {
            Label lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(x, 6),
                AutoSize = true
            };
            panel.Controls.Add(lbl);
        }

        private void AddBillRow(Panel panel, string description, string qty, string rate,
            string amount, int yPos, Color bgColor)
        {
            Panel rowPanel = new Panel
            {
                Location = new Point(0, yPos),
                Size = new Size(550, 22),
                BackColor = bgColor
            };

            Label lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 8),
                Location = new Point(8, 4),
                Size = new Size(290, 14),
                AutoEllipsis = true
            };

            Label lblQty = new Label
            {
                Text = qty,
                Font = new Font("Segoe UI", 8),
                Location = new Point(315, 4),
                AutoSize = true
            };

            Label lblRate = new Label
            {
                Text = rate,
                Font = new Font("Segoe UI", 8),
                Location = new Point(380, 4),
                AutoSize = true
            };

            Label lblAmount = new Label
            {
                Text = amount,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Location = new Point(460, 4),
                AutoSize = true
            };

            rowPanel.Controls.AddRange(new Control[] { lblDesc, lblQty, lblRate, lblAmount });
            panel.Controls.Add(rowPanel);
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
            this.ClientSize = new Size(620, 580);
            this.Name = "InvoiceForm";
            this.ResumeLayout(false);
        }
    }
}