using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
using TourismGuideApp.Database;

namespace TourismGuideApp.Forms
{
    public partial class FrmAttractions : Form
    {
        private int selectedAttractionId = 0;
        private string imageFileName = "";
        private string targetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Attractions");

        public FrmAttractions()
        {
            InitializeComponent();
        }

        private void FrmAttractions_Load(object sender, EventArgs e)
        {
            // Ensure image directory exists
            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            LoadCategories();
            LoadAttractionsData();
            ClearFields();
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Historical");
            cmbCategory.Items.Add("Nature");
            cmbCategory.Items.Add("Beach");
            cmbCategory.Items.Add("Religious");
            cmbCategory.Items.Add("Wildlife");
            cmbCategory.SelectedIndex = 0;
        }

        private void LoadAttractionsData()
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = "SELECT attraction_id, name, category, location, description, image_path FROM tourist_attractions";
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
                MessageBox.Show("Error loading attractions: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string sourcePath = openFileDialog.FileName;
                        imageFileName = Guid.NewGuid().ToString() + Path.GetExtension(sourcePath);
                        string destPath = Path.Combine(targetFolder, imageFileName);

                        File.Copy(sourcePath, destPath, true);
                        pictureBoxAttraction.Image = Image.FromFile(destPath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error uploading image: " + ex.Message, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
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
                    string query = "INSERT INTO tourist_attractions (name, category, location, description, image_path) VALUES (@name, @category, @location, @description, @image_path)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@category", cmbCategory.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@location", txtLocation.Text.Trim());
                        cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@image_path", string.IsNullOrEmpty(imageFileName) ? (object)DBNull.Value : imageFileName);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Attraction added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                LoadAttractionsData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting attraction: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAttractionId == 0)
            {
                MessageBox.Show("Please select an attraction to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE tourist_attractions SET name = @name, category = @category, location = @location, description = @description, image_path = @image_path WHERE attraction_id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedAttractionId);
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@category", cmbCategory.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@location", txtLocation.Text.Trim());
                        cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@image_path", string.IsNullOrEmpty(imageFileName) ? (object)DBNull.Value : imageFileName);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Attraction updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                LoadAttractionsData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating attraction: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAttractionId == 0)
            {
                MessageBox.Show("Please select an attraction to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this attraction?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = DBConnection.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM tourist_attractions WHERE attraction_id = @id";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedAttractionId);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Attraction deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    LoadAttractionsData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting attraction: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = guna2DataGridView1.Rows[e.RowIndex];
                selectedAttractionId = Convert.ToInt32(row.Cells["attraction_id"].Value);
                txtName.Text = row.Cells["name"].Value.ToString();
                cmbCategory.SelectedItem = row.Cells["category"].Value.ToString();
                txtLocation.Text = row.Cells["location"].Value.ToString();
                txtDescription.Text = row.Cells["description"].Value?.ToString() ?? "";

                imageFileName = row.Cells["image_path"].Value?.ToString() ?? "";
                if (!string.IsNullOrEmpty(imageFileName))
                {
                    string fullPath = Path.Combine(targetFolder, imageFileName);
                    if (File.Exists(fullPath))
                    {
                        pictureBoxAttraction.Image = Image.FromFile(fullPath);
                    }
                    else
                    {
                        pictureBoxAttraction.Image = null;
                    }
                }
                else
                {
                    pictureBoxAttraction.Image = null;
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = "SELECT attraction_id, name, category, location, description, image_path FROM tourist_attractions WHERE name LIKE @search OR location LIKE @search";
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
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Attraction name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Location is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLocation.Focus();
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            selectedAttractionId = 0;
            imageFileName = "";
            txtName.Clear();
            txtLocation.Clear();
            txtDescription.Clear();
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            pictureBoxAttraction.Image = null;
            txtName.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}