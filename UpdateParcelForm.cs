using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParcelManagementSystem
{
    public partial class UpdateParcelForm : Form
    {
        public UpdateParcelForm()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string parcelID = txtParcelID.Text.Trim();
            string newStatus = cmbStatus.Text;

            if (parcelID == "" || newStatus == "")
            {
                MessageBox.Show("Enter Parcel ID and select a status.");
                return;
            }

            string connectionString = @"Server=DESKTOP-R9QQ598;Database=ParcelDB;Trusted_Connection=True;";
            string query = "UPDATE Parcels SET Status = @Status WHERE ParcelID = @ParcelID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ParcelID", parcelID);
                    cmd.Parameters.AddWithValue("@Status", newStatus);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        lblMessage.Text = "✅ Status updated successfully!";
                    }
                    else
                    {
                        lblMessage.Text = "❌ Parcel not found.";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
