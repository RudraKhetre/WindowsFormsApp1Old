using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WindowsFormsApp1
{
    public partial class Login : Form
    {
        // Simulated "user management records" (for demo)
        private Dictionary<string, (string Password, string Country, string CorporateId, bool IsActive)> users;

        public Login()
        {
            InitializeComponent();

            // Setup user dictionary (UserID → details)
            users = new Dictionary<string, (string, string, string, bool)>()
            {
                { "admin", ("1234", "India", "1001", true) },
                { "user1", ("pass@123", "USA", "2002", false) } // inactive example
            };

            // Populate country dropdown (configurable)
            cmbCountry.Items.AddRange(new object[] { "India", "USA", "UK", "Canada" });
            cmbCountry.SelectedIndex = -1;

            // Event handlers
            btnLogin.Click += BtnLogin_Click;
            btnCancel.Click += BtnCancel_Click;
            cmbCountry.SelectedIndexChanged += CmbCountry_SelectedIndexChanged;

            // Corporate ID textbox → ReadOnly
            txtCorporateId.ReadOnly = true;
        }

        // Auto-fill Corporate ID based on country
        private void CmbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCountry = cmbCountry.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedCountry)) return;

            // Example mapping (can be pulled from config/db)
            switch (selectedCountry)
            {
                case "India": txtCorporateId.Text = "1001"; break;
                case "USA": txtCorporateId.Text = "2002"; break;
                case "UK": txtCorporateId.Text = "3003"; break;
                case "Canada": txtCorporateId.Text = "4004"; break;
                default: txtCorporateId.Text = string.Empty; break;
            }
        }

        // Login button validation
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string loginId = txtLoginId.Text.Trim();
            string password = txtPassword.Text.Trim();
            string country = cmbCountry.SelectedItem?.ToString();
            string corporateId = txtCorporateId.Text.Trim();

            // 1. Mandatory fields validation
            if (string.IsNullOrEmpty(loginId))
            {
                MessageBox.Show("Login ID is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(country))
            {
                MessageBox.Show("Please select a country.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(corporateId))
            {
                MessageBox.Show("Corporate ID is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Check user exists
            if (!users.ContainsKey(loginId))
            {
                MessageBox.Show("Invalid User ID.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var userData = users[loginId];

            // 3. Validate password
            if (userData.Password != password)
            {
                MessageBox.Show("Incorrect password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. Validate country
            if (userData.Country != country)
            {
                MessageBox.Show("Selected country does not match user's country.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 5. Validate corporate ID
            if (userData.CorporateId != corporateId)
            {
                MessageBox.Show("Corporate ID does not match.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 6. Validate user active status
            if (!userData.IsActive)
            {
                MessageBox.Show("User is not Active. Contact Administrator.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // SUCCESS → Open Update Root Directory Name screen
            MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Hide Login Form
            this.Hide();

            // Open Update Root Directory Name Form
            URDN updateForm = new URDN();
            updateForm.Show();
        }

        // Cancel button
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Label event (not needed)
        private void lblLoginId_Click(object sender, EventArgs e)
        {
            // Can be ignored
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
