using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CourierManagementSystem.Models;
using CourierManagementSystem.Database;


namespace ParcelManagementSystem
{
    public partial class ParcelForm : Form
    {
        public ParcelForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1️⃣ Create a Parcel object and fill with user input
            var parcel = new Parcel
            {
                Sender = txtSender.Text,                   // Sender name from textbox
                Receiver = txtReceiver.Text,                 // Receiver name
                Weight = double.Parse(txtWeight.Text),     // Convert weight text to number
                Cost = decimal.Parse(txtCost.Text),      // Convert cost text to decimal
                Status = "Pending"                         // Default status
            };

            // 2️⃣ Save to database and get new ParcelID back
            var repo = new ParcelRepository();              // Create repo object
            int id = repo.AddParcel(parcel);                // AddParcel returns the new ID

            // 3️⃣ Show success message with the new ParcelID
            MessageBox.Show($"Parcel added! ID: {id} 🎉");

            // 4️⃣ Clear input boxes for next entry
            txtSender.Clear();
            txtReceiver.Clear();
            txtWeight.Clear();
            txtCost.Clear();
        }
    }
}
