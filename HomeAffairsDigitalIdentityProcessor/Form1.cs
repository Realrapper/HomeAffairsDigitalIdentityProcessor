using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HomeAffairsDigitalIdentityProcessor
{
    public partial class Form1 : Form
    {
        CitizenProfile profile;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            profile = new CitizenProfile(
                txtName.Text,
                txtID.Text,
                cmbCitizen.Text
            );

            lblResult.Text = profile.ValidateID();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (profile == null)
            {
                MessageBox.Show("Please validate ID first.");
                return;
            }

            string summary =
$@"==== DIGITAL CITIZEN SUMMARY ====
Name: {profile.FullName}
ID Number: {profile.IDNumber}
Age: {profile.Age}
Citizenship: {profile.CitizenshipStatus}
Validation: {profile.ValidateID()}
Processed at: Home Affairs Digital Desk
Timestamp: {DateTime.Now:yyyy/MM/dd HH:mm:ss}";

            txtOutput.Text = summary;
        }
    }
}