using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;
using TourismGuideApp.Database;

namespace TourismGuideApp.Forms
{
    public partial class FrmReviews : Form
    {
        private int selectedReviewId = 0;

        public FrmReviews()
        {
            InitializeComponent();
        }

        private void FrmReviews_Load(object sender, EventArgs e)
        {
            LoadRatings();
            LoadReviewsData();
            ClearFields();
        }

        private void LoadRatings()
        {
            cmbRating.Items.Clear();
            for (int i = 1; i <= 5; i++)
            {
                cmbRating.Items.Add(i.ToString() + " Star" + (i > 1 ? "s" : ""));
            }
            cmbRating.SelectedIndex = 4; // Default to 5 Stars
        }

        private void LoadReviewsData()
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = "SELECT review_id, tourist_name, attraction_name, rating, comment, review_date FROM reviews";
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
                MessageBox.Show("Error loading reviews: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = "INSERT INTO reviews (tourist_name, attraction_name, rating, comment, review_date) VALUES (@touristName, @attractionName, @rating, @comment, @reviewDate)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@touristName", txtTouristName.Text.Trim());
                        cmd.Parameters.AddWithValue("@attractionName", txtAttractionName.Text.Trim());
                        cmd.Parameters.AddWithValue("@rating", cmbRating.SelectedIndex + 1);
                        cmd.Parameters.AddWithValue("@comment", txtComment.Text.Trim());
                        cmd.Parameters.AddWithValue("@reviewDate", dtpReviewDate.Value.Date);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Review added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                LoadReviewsData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving review: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedReviewId == 0)
            {
                MessageBox.Show("Please select a review to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE reviews SET tourist_name = @touristName, attraction_name = @attractionName, rating = @rating, comment = @comment, review_date = @reviewDate WHERE review_id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedReviewId);
                        cmd.Parameters.AddWithValue("@touristName", txtTouristName.Text.Trim());
                        cmd.Parameters.AddWithValue("@attractionName", txtAttractionName.Text.Trim());
                        cmd.Parameters.AddWithValue("@rating", cmbRating.SelectedIndex + 1);
                        cmd.Parameters.AddWithValue("@comment", txtComment.Text.Trim());
                        cmd.Parameters.AddWithValue("@reviewDate", dtpReviewDate.Value.Date);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Review updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                LoadReviewsData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating review: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedReviewId == 0)
            {
                MessageBox.Show("Please select a review to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this review?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = DBConnection.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM reviews WHERE review_id = @id";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedReviewId);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Review deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    LoadReviewsData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting review: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = guna2DataGridView1.Rows[e.RowIndex];
                selectedReviewId = Convert.ToInt32(row.Cells["review_id"].Value);
                txtTouristName.Text = row.Cells["tourist_name"].Value.ToString();
                txtAttractionName.Text = row.Cells["attraction_name"].Value.ToString();

                int ratingVal = Convert.ToInt32(row.Cells["rating"].Value);
                if (ratingVal >= 1 && ratingVal <= 5)
                    cmbRating.SelectedIndex = ratingVal - 1;

                txtComment.Text = row.Cells["comment"].Value?.ToString() ?? "";

                if (row.Cells["review_date"].Value != DBNull.Value)
                    dtpReviewDate.Value = Convert.ToDateTime(row.Cells["review_date"].Value);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = "SELECT review_id, tourist_name, attraction_name, rating, comment, review_date FROM reviews WHERE tourist_name LIKE @search OR attraction_name LIKE @search";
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
            if (string.IsNullOrWhiteSpace(txtTouristName.Text))
            {
                MessageBox.Show("Tourist name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTouristName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAttractionName.Text))
            {
                MessageBox.Show("Attraction name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAttractionName.Focus();
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            selectedReviewId = 0;
            txtTouristName.Clear();
            txtAttractionName.Clear();
            txtComment.Clear();
            if (cmbRating.Items.Count > 0) cmbRating.SelectedIndex = 4;
            dtpReviewDate.Value = DateTime.Now;
            txtTouristName.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}