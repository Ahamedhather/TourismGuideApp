using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;
using TourismGuideApp.Database;

namespace TourismGuideApp.Forms
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();

            SetupDashboard();
            SetupMenuEvents();

            ShowDashboard();
        }

        // =========================================
        // DASHBOARD INITIALIZATION
        // =========================================

        private void SetupDashboard()
        {
            this.Text = "Tourism Guide Application";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10F);

            // Sidebar
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 230;
            sidebar.FillColor = Color.FromArgb(25, 35, 55);

            // Header
            header.Dock = DockStyle.Top;
            header.Height = 70;
            header.FillColor = Color.White;

            // Content
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.FillColor = Color.FromArgb(245, 247, 250);

            // Logo
            lblLogo.Text = "TOURISM GUIDE";
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(20, 25);
            lblLogo.AutoSize = true;

            // Subtitle
            lblSubtitle.Text = "SRI LANKA";
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.Silver;
            lblSubtitle.Location = new Point(23, 58);
            lblSubtitle.AutoSize = true;

            // Header title
            lblPageTitle.Text = "Dashboard";
            lblPageTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblPageTitle.Location = new Point(25, 20);
            lblPageTitle.AutoSize = true;

            // Welcome label
            lblWelcome.Text = "Welcome, Administrator";
            lblWelcome.Font = new Font("Segoe UI", 10F);
            lblWelcome.ForeColor = Color.Gray;
            lblWelcome.AutoSize = true;

            // Menu buttons
            ConfigureMenuButton(btnDashboard, "Dashboard", 115);
            ConfigureMenuButton(btnAttractions, "Tourist Attractions", 170);
            ConfigureMenuButton(btnFacilities, "Nearby Facilities", 225);
            ConfigureMenuButton(btnMap, "Interactive Map", 280);
            ConfigureMenuButton(btnItinerary, "Travel Itinerary", 335);
            ConfigureMenuButton(btnReviews, "Ratings & Reviews", 390);

            // Exit button
            btnExit.Text = "Exit Application";
            btnExit.Size = new Size(206, 45);
            btnExit.FillColor = Color.FromArgb(192, 57, 43);
            btnExit.ForeColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExit.BorderRadius = 8;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // Dashboard cards
            ConfigureCard(cardAttractions, lblAttractionCount, "Tourist Attractions", Color.FromArgb(52, 152, 219), 30);
            ConfigureCard(cardFacilities, lblFacilityCount, "Nearby Facilities", Color.FromArgb(46, 204, 113), 270);
            ConfigureCard(cardItinerary, lblItineraryCount, "Travel Itineraries", Color.FromArgb(155, 89, 182), 510);
            ConfigureCard(cardReviews, lblReviewCount, "Ratings & Reviews", Color.FromArgb(230, 126, 34), 750);

            PositionResponsiveControls();

            this.Resize += FrmMain_Resize;
        }

        // =========================================
        // LOAD DASHBOARD COUNTS FROM MYSQL
        // =========================================

        private void LoadDashboardCounts()
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();

                    // Tourist Attractions Count
                    string attractionQuery = "SELECT COUNT(*) FROM tourist_attractions";
                    using (MySqlCommand cmd = new MySqlCommand(attractionQuery, conn))
                    {
                        lblAttractionCount.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                    }

                    // Nearby Facilities Count
                    string facilityQuery = "SELECT COUNT(*) FROM nearby_facilities";
                    using (MySqlCommand cmd = new MySqlCommand(facilityQuery, conn))
                    {
                        lblFacilityCount.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                    }

                    // Travel Itineraries Count
                    string itineraryQuery = "SELECT COUNT(*) FROM itineraries";
                    using (MySqlCommand cmd = new MySqlCommand(itineraryQuery, conn))
                    {
                        lblItineraryCount.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                    }

                    // Reviews Count
                    string reviewQuery = "SELECT COUNT(*) FROM reviews";
                    using (MySqlCommand cmd = new MySqlCommand(reviewQuery, conn))
                    {
                        lblReviewCount.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Unable to load dashboard data from MySQL.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureMenuButton(Guna2Button button, string buttonText, int y)
        {
            button.Text = buttonText;
            button.Size = new Size(206, 45);
            button.Location = new Point(12, y);

            button.FillColor = Color.FromArgb(25, 35, 55);
            button.ForeColor = Color.White;

            button.Font = new Font("Segoe UI", 10F);
            button.BorderRadius = 8;

            button.TextAlign = HorizontalAlignment.Left;
            button.Padding = new Padding(12, 0, 0, 0);

            button.HoverState.FillColor = Color.FromArgb(41, 128, 185);
            button.Cursor = Cursors.Hand;
        }

        // =========================================
        // CONFIGURE DASHBOARD CARDS
        // =========================================

        private void ConfigureCard(Guna2Panel card, Label countLabel, string title, Color accentColor, int x)
        {
            card.Size = new Size(220, 140);
            card.Location = new Point(x, 115);

            card.FillColor = Color.White;
            card.BorderRadius = 12;

            card.ShadowDecoration.Enabled = true;
            card.ShadowDecoration.Depth = 5;

            // Card title
            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gray;
            lblTitle.Location = new Point(22, 25);
            lblTitle.AutoSize = true;

            card.Controls.Add(lblTitle);

            // Count label
            countLabel.Text = "0";
            countLabel.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            countLabel.ForeColor = accentColor;
            countLabel.Location = new Point(22, 60);
            countLabel.AutoSize = true;

            // Accent bar
            Guna2Panel accent = new Guna2Panel();
            accent.FillColor = accentColor;
            accent.Size = new Size(6, 140);
            accent.Dock = DockStyle.Left;

            card.Controls.Add(countLabel);
            card.Controls.Add(accent);
        }

        // =========================================
        // MENU EVENTS
        // =========================================

        private void SetupMenuEvents()
        {
            btnDashboard.Click += MenuButton_Click;
            btnAttractions.Click += MenuButton_Click;
            btnFacilities.Click += MenuButton_Click;
            btnMap.Click += MenuButton_Click;
            btnItinerary.Click += MenuButton_Click;
            btnReviews.Click += MenuButton_Click;

            btnExit.Click += BtnExit_Click;
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Guna2Button button = sender as Guna2Button;
            if (button == null) return;

            lblPageTitle.Text = button.Text;

            if (button == btnDashboard)
            {
                ShowDashboard();
            }
            else if (button == btnAttractions)
            {
                OpenChildForm(new FrmAttractions());
            }
            else if (button == btnFacilities)
            {
                OpenChildForm(new FrmFacilities());
            }
            else if (button == btnMap)
            {
                OpenChildForm(new FrmMap());
            }
            else if (button == btnItinerary)
            {
                OpenChildForm(new FrmItinerary());
            }
            else if (button == btnReviews)
            {
                OpenChildForm(new FrmReviews());
            }
        }

        // =========================================
        // SHOW DASHBOARD
        // =========================================

        private void ShowDashboard()
        {
            contentPanel.Controls.Clear();

            Label lblTitle = new Label();
            lblTitle.Text = "Tourism Dashboard";
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(30, 25);
            lblTitle.AutoSize = true;

            contentPanel.Controls.Add(lblTitle);

            Label lblDescription = new Label();
            lblDescription.Text = "Manage tourist destinations and travel information.";
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.Gray;
            lblDescription.Location = new Point(33, 65);
            lblDescription.AutoSize = true;

            contentPanel.Controls.Add(lblDescription);

            // Add dashboard cards
            contentPanel.Controls.Add(cardAttractions);
            contentPanel.Controls.Add(cardFacilities);
            contentPanel.Controls.Add(cardItinerary);
            contentPanel.Controls.Add(cardReviews);

            LoadDashboardCounts();
        }

        // =========================================
        // EMBED CHILD MODULE FORMS INTO PANEL
        // =========================================

        private void OpenChildForm(Form childForm)
        {
            contentPanel.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(childForm);
            childForm.Show();
        }

        // =========================================
        // RESPONSIVE CONTROLS
        // =========================================

        private void FrmMain_Resize(object sender, EventArgs e)
        {
            PositionResponsiveControls();
        }

        private void PositionResponsiveControls()
        {
            if (lblWelcome != null && header != null)
            {
                lblWelcome.Location = new Point(Math.Max(250, header.ClientSize.Width - lblWelcome.Width - 30), 25);
            }

            if (btnExit != null && sidebar != null)
            {
                btnExit.Location = new Point(12, Math.Max(500, sidebar.ClientSize.Height - 60));
            }
        }

        // =========================================
        // EXIT APPLICATION
        // =========================================

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}