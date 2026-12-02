using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using TourismGuideApp.Database;

namespace TourismGuideApp.Forms
{
    public partial class FrmMap : Form
    {
        private GMapOverlay markersOverlay;
        private GMapOverlay routesOverlay;

        public FrmMap()
        {
            InitializeComponent();
        }

        private void FrmMap_Load(object sender, EventArgs e)
        {
            InitializeMap();
            LoadAttractionsOnMap();
        }

        private void InitializeMap()
        {
            // Switch to ArcGIS provider to completely bypass OpenStreetMap 403 blocks
            gMapControl1.MapProvider = ArcGIS_World_Street_MapProvider.Instance;
            gMapControl1.Manager.Mode = AccessMode.ServerAndCache;

            // Configure control settings for Sri Lanka
            gMapControl1.Position = new PointLatLng(7.8731, 80.7718);
            gMapControl1.MinZoom = 5;
            gMapControl1.MaxZoom = 20;
            gMapControl1.Zoom = 8;
            gMapControl1.ShowCenter = false;
            gMapControl1.DragButton = MouseButtons.Left;

            gMapControl1.Overlays.Clear();

            // Initialize overlays
            markersOverlay = new GMapOverlay("markers");
            routesOverlay = new GMapOverlay("routes");

            gMapControl1.Overlays.Add(markersOverlay);
            gMapControl1.Overlays.Add(routesOverlay);
        }

        private void LoadAttractionsOnMap()
        {
            if (markersOverlay == null) return;
            markersOverlay.Markers.Clear();

            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT name, category, location, latitude, longitude FROM tourist_attractions";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string name = reader["name"].ToString();
                                string category = reader["category"].ToString();
                                string location = reader["location"].ToString();
                                double lat = Convert.ToDouble(reader["latitude"]);
                                double lng = Convert.ToDouble(reader["longitude"]);

                                PointLatLng point = new PointLatLng(lat, lng);

                                GMapMarker marker = new GMarkerGoogle(point, GMarkerGoogleType.red_dot);
                                marker.ToolTipText = $"{name}\nCategory: {category}\nLocation: {location}";
                                marker.ToolTipMode = MarkerTooltipMode.OnMouseOver;

                                markersOverlay.Markers.Add(marker);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading map markers: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPlotRoute_Click(object sender, EventArgs e)
        {
            if (routesOverlay == null) return;
            routesOverlay.Routes.Clear();

            PointLatLng startPoint = new PointLatLng(6.9271, 79.8612);
            PointLatLng endPoint = new PointLatLng(7.9570, 80.7603);

            System.Collections.Generic.List<PointLatLng> points = new System.Collections.Generic.List<PointLatLng>();
            points.Add(startPoint);
            points.Add(endPoint);

            GMapRoute route = new GMapRoute(points, "Colombo to Sigiriya Route");
            route.Stroke = new Pen(Color.Blue, 4);

            routesOverlay.Routes.Add(route);
            gMapControl1.ZoomAndCenterRoute(route);
        }

        private void btnClearRoute_Click(object sender, EventArgs e)
        {
            if (routesOverlay != null)
            {
                routesOverlay.Routes.Clear();
            }
            gMapControl1.Position = new PointLatLng(7.8731, 80.7718);
            gMapControl1.Zoom = 8;
        }
    }
}