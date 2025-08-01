using CourierManagementSystem.Models;
using System;
using System.Data.SqlClient;

namespace CourierManagementSystem.Database
{
    public class ParcelRepository
    {
        private DBConnection _db = new DBConnection();

        public int AddParcel(Parcel parcel)
        {
            using (SqlConnection conn = _db.GetConnection())
            {
                string sql = @"
          INSERT INTO Parcels 
            (Sender, Receiver, Weight, Cost, Status)
          VALUES 
            (@Sender, @Receiver, @Weight, @Cost, @Status);
          SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Sender", parcel.Sender);
                cmd.Parameters.AddWithValue("@Receiver", parcel.Receiver);
                cmd.Parameters.AddWithValue("@Weight", parcel.Weight);
                cmd.Parameters.AddWithValue("@Cost", parcel.Cost);
                cmd.Parameters.AddWithValue("@Status", parcel.Status);

                conn.Open();
                int newId = Convert.ToInt32(cmd.ExecuteScalar());
                return newId;
            }
        }

    }
}
