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

namespace ParcelManagementSystem.forms
{
    public partial class TrackParcelForm : Form
    {
        public TrackParcelForm()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string parcelId = txtParcelID.Text.Trim();

            if (parcelId == "")
            {
                MessageBox.Show("Please enter a Parcel ID");
                return;
            }

            string connStr = @"Server=DESKTOP-R9QQ598;Database=ParcelDB;Trusted_Connection=True;";
            string query = "SELECT Status FROM Parcels WHERE ParcelID = @ParcelID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ParcelID", parcelId);

                try
                {
                    conn.Open();
                    var result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        lblStatus.Text = result.ToString();
                    }
                    else
                    {
                        lblStatus.Text = "Parcel not found ❌.";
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
