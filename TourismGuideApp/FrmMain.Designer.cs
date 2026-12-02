
using Guna.UI2.WinForms;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms;

namespace TourismGuideApp.Forms
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        // Panels
        private Guna2Panel sidebar;
        private Guna2Panel header;
        private Guna2Panel contentPanel;

        // Labels
        private Label lblLogo;
        private Label lblSubtitle;
        private Label lblPageTitle;
        private Label lblWelcome;

        // Menu buttons
        private Guna2Button btnDashboard;
        private Guna2Button btnAttractions;
        private Guna2Button btnFacilities;
        private Guna2Button btnMap;
        private Guna2Button btnItinerary;
        private Guna2Button btnReviews;
        private Guna2Button btnExit;

        // Dashboard cards
        private Guna2Panel cardAttractions;
        private Guna2Panel cardFacilities;
        private Guna2Panel cardItinerary;
        private Guna2Panel cardReviews;

        // Dashboard count labels
        private Label lblAttractionCount;
        private Label lblFacilityCount;
        private Label lblItineraryCount;
        private Label lblReviewCount;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.sidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.btnAttractions = new Guna.UI2.WinForms.Guna2Button();
            this.btnFacilities = new Guna.UI2.WinForms.Guna2Button();
            this.btnMap = new Guna.UI2.WinForms.Guna2Button();
            this.btnItinerary = new Guna.UI2.WinForms.Guna2Button();
            this.btnReviews = new Guna.UI2.WinForms.Guna2Button();
            this.btnExit = new Guna.UI2.WinForms.Guna2Button();
            this.header = new Guna.UI2.WinForms.Guna2Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.contentPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.cardAttractions = new Guna.UI2.WinForms.Guna2Panel();
            this.lblAttractionCount = new System.Windows.Forms.Label();
            this.cardFacilities = new Guna.UI2.WinForms.Guna2Panel();
            this.lblFacilityCount = new System.Windows.Forms.Label();
            this.cardItinerary = new Guna.UI2.WinForms.Guna2Panel();
            this.lblItineraryCount = new System.Windows.Forms.Label();
            this.cardReviews = new Guna.UI2.WinForms.Guna2Panel();
            this.lblReviewCount = new System.Windows.Forms.Label();
            this.sidebar.SuspendLayout();
            this.header.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.cardAttractions.SuspendLayout();
            this.cardFacilities.SuspendLayout();
            this.cardItinerary.SuspendLayout();
            this.cardReviews.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.Controls.Add(this.lblLogo);
            this.sidebar.Controls.Add(this.lblSubtitle);
            this.sidebar.Controls.Add(this.btnDashboard);
            this.sidebar.Controls.Add(this.btnAttractions);
            this.sidebar.Controls.Add(this.btnFacilities);
            this.sidebar.Controls.Add(this.btnMap);
            this.sidebar.Controls.Add(this.btnItinerary);
            this.sidebar.Controls.Add(this.btnReviews);
            this.sidebar.Controls.Add(this.btnExit);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(35)))), ((int)(((byte)(55)))));
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(230, 750);
            this.sidebar.TabIndex = 2;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogo.ForeColor = System.Drawing.Color.DarkRed;
            this.lblLogo.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblLogo.Location = new System.Drawing.Point(20, 25);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(192, 31);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "TOURISM GUIDE";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Black;
            this.lblSubtitle.Location = new System.Drawing.Point(23, 58);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(81, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "SRI LANKA";
            // 
            // btnDashboard
            // 
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(12, 115);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(206, 45);
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Text = "Dashboard";
            // 
            // btnAttractions
            // 
            this.btnAttractions.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAttractions.ForeColor = System.Drawing.Color.White;
            this.btnAttractions.Location = new System.Drawing.Point(12, 170);
            this.btnAttractions.Name = "btnAttractions";
            this.btnAttractions.Size = new System.Drawing.Size(206, 45);
            this.btnAttractions.TabIndex = 3;
            this.btnAttractions.Text = "Tourist Attractions";
            // 
            // btnFacilities
            // 
            this.btnFacilities.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFacilities.ForeColor = System.Drawing.Color.White;
            this.btnFacilities.Location = new System.Drawing.Point(12, 225);
            this.btnFacilities.Name = "btnFacilities";
            this.btnFacilities.Size = new System.Drawing.Size(206, 45);
            this.btnFacilities.TabIndex = 4;
            this.btnFacilities.Text = "Nearby Facilities";
            // 
            // btnMap
            // 
            this.btnMap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMap.ForeColor = System.Drawing.Color.White;
            this.btnMap.Location = new System.Drawing.Point(12, 280);
            this.btnMap.Name = "btnMap";
            this.btnMap.Size = new System.Drawing.Size(206, 45);
            this.btnMap.TabIndex = 5;
            this.btnMap.Text = "Interactive Map";
            // 
            // btnItinerary
            // 
            this.btnItinerary.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnItinerary.ForeColor = System.Drawing.Color.White;
            this.btnItinerary.Location = new System.Drawing.Point(12, 335);
            this.btnItinerary.Name = "btnItinerary";
            this.btnItinerary.Size = new System.Drawing.Size(206, 45);
            this.btnItinerary.TabIndex = 6;
            this.btnItinerary.Text = "Travel Itinerary";
            // 
            // btnReviews
            // 
            this.btnReviews.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReviews.ForeColor = System.Drawing.Color.White;
            this.btnReviews.Location = new System.Drawing.Point(12, 390);
            this.btnReviews.Name = "btnReviews";
            this.btnReviews.Size = new System.Drawing.Size(206, 45);
            this.btnReviews.TabIndex = 7;
            this.btnReviews.Text = "Ratings & Reviews";
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(12, 650);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(206, 45);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "Exit Application";
            // 
            // header
            // 
            this.header.Controls.Add(this.lblPageTitle);
            this.header.Controls.Add(this.lblWelcome);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.FillColor = System.Drawing.Color.White;
            this.header.Location = new System.Drawing.Point(230, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(1154, 70);
            this.header.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPageTitle.Location = new System.Drawing.Point(25, 20);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(157, 37);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblWelcome.ForeColor = System.Drawing.Color.Gray;
            this.lblWelcome.Location = new System.Drawing.Point(950, 25);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(193, 23);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome, Administrator";
            // 
            // contentPanel
            // 
            this.contentPanel.Controls.Add(this.cardAttractions);
            this.contentPanel.Controls.Add(this.cardFacilities);
            this.contentPanel.Controls.Add(this.cardItinerary);
            this.contentPanel.Controls.Add(this.cardReviews);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.contentPanel.Location = new System.Drawing.Point(230, 70);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1154, 680);
            this.contentPanel.TabIndex = 0;
            // 
            // cardAttractions
            // 
            this.cardAttractions.Controls.Add(this.lblAttractionCount);
            this.cardAttractions.Location = new System.Drawing.Point(30, 115);
            this.cardAttractions.Name = "cardAttractions";
            this.cardAttractions.Size = new System.Drawing.Size(220, 140);
            this.cardAttractions.TabIndex = 0;
            // 
            // lblAttractionCount
            // 
            this.lblAttractionCount.AutoSize = true;
            this.lblAttractionCount.Location = new System.Drawing.Point(22, 60);
            this.lblAttractionCount.Name = "lblAttractionCount";
            this.lblAttractionCount.Size = new System.Drawing.Size(14, 16);
            this.lblAttractionCount.TabIndex = 0;
            this.lblAttractionCount.Text = "0";
            // 
            // cardFacilities
            // 
            this.cardFacilities.Controls.Add(this.lblFacilityCount);
            this.cardFacilities.Location = new System.Drawing.Point(270, 115);
            this.cardFacilities.Name = "cardFacilities";
            this.cardFacilities.Size = new System.Drawing.Size(220, 140);
            this.cardFacilities.TabIndex = 1;
            // 
            // lblFacilityCount
            // 
            this.lblFacilityCount.AutoSize = true;
            this.lblFacilityCount.Location = new System.Drawing.Point(22, 60);
            this.lblFacilityCount.Name = "lblFacilityCount";
            this.lblFacilityCount.Size = new System.Drawing.Size(14, 16);
            this.lblFacilityCount.TabIndex = 0;
            this.lblFacilityCount.Text = "0";
            // 
            // cardItinerary
            // 
            this.cardItinerary.Controls.Add(this.lblItineraryCount);
            this.cardItinerary.Location = new System.Drawing.Point(510, 115);
            this.cardItinerary.Name = "cardItinerary";
            this.cardItinerary.Size = new System.Drawing.Size(220, 140);
            this.cardItinerary.TabIndex = 2;
            // 
            // lblItineraryCount
            // 
            this.lblItineraryCount.AutoSize = true;
            this.lblItineraryCount.Location = new System.Drawing.Point(22, 60);
            this.lblItineraryCount.Name = "lblItineraryCount";
            this.lblItineraryCount.Size = new System.Drawing.Size(14, 16);
            this.lblItineraryCount.TabIndex = 0;
            this.lblItineraryCount.Text = "0";
            // 
            // cardReviews
            // 
            this.cardReviews.Controls.Add(this.lblReviewCount);
            this.cardReviews.Location = new System.Drawing.Point(750, 115);
            this.cardReviews.Name = "cardReviews";
            this.cardReviews.Size = new System.Drawing.Size(220, 140);
            this.cardReviews.TabIndex = 3;
            // 
            // lblReviewCount
            // 
            this.lblReviewCount.AutoSize = true;
            this.lblReviewCount.Location = new System.Drawing.Point(22, 60);
            this.lblReviewCount.Name = "lblReviewCount";
            this.lblReviewCount.Size = new System.Drawing.Size(14, 16);
            this.lblReviewCount.TabIndex = 0;
            this.lblReviewCount.Text = "0";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1384, 750);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.header);
            this.Controls.Add(this.sidebar);
            this.MinimumSize = new System.Drawing.Size(1050, 650);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tourism Guide Application";
            this.sidebar.ResumeLayout(false);
            this.sidebar.PerformLayout();
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.cardAttractions.ResumeLayout(false);
            this.cardAttractions.PerformLayout();
            this.cardFacilities.ResumeLayout(false);
            this.cardFacilities.PerformLayout();
            this.cardItinerary.ResumeLayout(false);
            this.cardItinerary.PerformLayout();
            this.cardReviews.ResumeLayout(false);
            this.cardReviews.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
