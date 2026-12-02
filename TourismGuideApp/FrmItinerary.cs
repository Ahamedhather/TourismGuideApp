using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TourismGuideApp.Database;

namespace TourismGuideApp.Forms
{
    public partial class FrmItinerary : Form
    {
        private int selectedItineraryId = 0;

        public FrmItinerary()
        {
            InitializeComponent();
        }

        private void FrmItinerary_Load(object sender, EventArgs e)
        {
            LoadItineraryData();
            ClearFields();
        }

        private void LoadItineraryData()
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = "SELECT itinerary_id, title, destination, start_date, end_date, description FROM itineraries";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        guna2DataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading itineraries: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO itineraries (title, destination, start_date, end_date, description) VALUES (@title, @destination, @startDate, @endDate, @description)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                        cmd.Parameters.AddWithValue("@destination", txtDestination.Text.Trim());
                        cmd.Parameters.AddWithValue("@startDate", dtpStartDate.Value.Date);
                        cmd.Parameters.AddWithValue("@endDate", dtpEndDate.Value.Date);
                        cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Travel itinerary created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                LoadItineraryData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving itinerary: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedItineraryId == 0)
            {
                MessageBox.Show("Please select an itinerary to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE itineraries SET title = @title, destination = @destination, start_date = @startDate, end_date = @endDate, description = @description WHERE itinerary_id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedItineraryId);
                        cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                        cmd.Parameters.AddWithValue("@destination", txtDestination.Text.Trim());
                        cmd.Parameters.AddWithValue("@startDate", dtpStartDate.Value.Date);
                        cmd.Parameters.AddWithValue("@endDate", dtpEndDate.Value.Date);
                        cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Itinerary updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                LoadItineraryData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating itinerary: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedItineraryId == 0)
            {
                MessageBox.Show("Please select an itinerary to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this itinerary?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = DBConnection.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM itineraries WHERE itinerary_id = @id";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedItineraryId);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Itinerary deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    LoadItineraryData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting itinerary: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = guna2DataGridView1.Rows[e.RowIndex];
                selectedItineraryId = Convert.ToInt32(row.Cells["itinerary_id"].Value);
                txtTitle.Text = row.Cells["title"].Value.ToString();
                txtDestination.Text = row.Cells["destination"].Value.ToString();

                if (row.Cells["start_date"].Value != DBNull.Value)
                    dtpStartDate.Value = Convert.ToDateTime(row.Cells["start_date"].Value);

                if (row.Cells["end_date"].Value != DBNull.Value)
                    dtpEndDate.Value = Convert.ToDateTime(row.Cells["end_date"].Value);

                txtDescription.Text = row.Cells["description"].Value?.ToString() ?? "";
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = "SELECT itinerary_id, title, destination, start_date, end_date, description FROM itineraries WHERE title LIKE @search OR destination LIKE @search";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        guna2DataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Itinerary title is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDestination.Text))
            {
                MessageBox.Show("Destination is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDestination.Focus();
                return false;
            }
            if (dtpStartDate.Value.Date > dtpEndDate.Value.Date)
            {
                MessageBox.Show("Start date cannot be later than end date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpStartDate.Focus();
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            selectedItineraryId = 0;
            txtTitle.Clear();
            txtDestination.Clear();
            txtDescription.Clear();
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now.AddDays(1);
            txtTitle.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}