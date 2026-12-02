namespace TourismGuideApp.Forms
{
    partial class FrmMap
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.gMapControl1 = new GMap.NET.WindowsForms.GMapControl();
            this.btnPlotRoute = new Guna.UI2.WinForms.Guna2Button();
            this.btnClearRoute = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // gMapControl1
            // 
            this.gMapControl1.Bearing = 0F;
            this.gMapControl1.CanDragMap = true;
            this.gMapControl1.GrayScaleMode = false;
            this.gMapControl1.MarkersEnabled = true;
            this.gMapControl1.MaxZoom = 20;
            this.gMapControl1.MinZoom = 2;
            this.gMapControl1.Name = "gMapControl1";
            this.gMapControl1.PolygonsEnabled = true;
            this.gMapControl1.ShowTileGridLines = false;
            this.gMapControl1.Size = new System.Drawing.Size(700, 500);
            this.gMapControl1.TabIndex = 0;
            this.gMapControl1.Zoom = 0D;
            this.gMapControl1.Location = new System.Drawing.Point(20, 20);
            // 
            // btnPlotRoute
            // 
            this.btnPlotRoute.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPlotRoute.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPlotRoute.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPlotRoute.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPlotRoute.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPlotRoute.ForeColor = System.Drawing.Color.White;
            this.btnPlotRoute.Location = new System.Drawing.Point(740, 20);
            this.btnPlotRoute.Name = "btnPlotRoute";
            this.btnPlotRoute.Size = new System.Drawing.Size(140, 40);
            this.btnPlotRoute.TabIndex = 1;
            this.btnPlotRoute.Text = "Plot Sample Route";
            this.btnPlotRoute.Click += new System.EventHandler(this.btnPlotRoute_Click);
            // 
            // btnClearRoute
            // 
            this.btnClearRoute.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClearRoute.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClearRoute.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClearRoute.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClearRoute.FillColor = System.Drawing.Color.Gray;
            this.btnClearRoute.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClearRoute.ForeColor = System.Drawing.Color.White;
            this.btnClearRoute.Location = new System.Drawing.Point(740, 75);
            this.btnClearRoute.Name = "btnClearRoute";
            this.btnClearRoute.Size = new System.Drawing.Size(140, 40);
            this.btnClearRoute.TabIndex = 2;
            this.btnClearRoute.Text = "Clear Route";
            this.btnClearRoute.Click += new System.EventHandler(this.btnClearRoute_Click);
            // 
            // FrmMap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(910, 550);
            this.Controls.Add(this.btnClearRoute);
            this.Controls.Add(this.btnPlotRoute);
            this.Controls.Add(this.gMapControl1);
            this.Name = "FrmMap";
            this.Text = "Interactive Tourist Map";
            this.Load += new System.EventHandler(this.FrmMap_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private GMap.NET.WindowsForms.GMapControl gMapControl1;
        private Guna.UI2.WinForms.Guna2Button btnPlotRoute;
        private Guna.UI2.WinForms.Guna2Button btnClearRoute;
    }
}