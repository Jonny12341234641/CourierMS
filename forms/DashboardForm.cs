using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParcelManagementSystem.forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var form = new UpdateParcelForm();
            form.ShowDialog();  // opens Update Status
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new ParcelForm();
            form.ShowDialog();  // opens Add Parcel
        }

        private void btnTrack_Click(object sender, EventArgs e)
        {
            var form = new TrackParcelForm();
            form.ShowDialog();  // opens Track Parcel
        }
    }
}
