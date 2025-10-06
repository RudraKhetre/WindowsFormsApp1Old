using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class URDN : Form
    {
        // A list to hold all the submission records.
        private List<SubmissionRecord> allRecords;

        public URDN()
        {
            InitializeComponent();
        }

        private void URDN_Load(object sender, EventArgs e)
        {
            // --- Setup Event Handlers ---
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            this.btnSubmit.Click += new System.EventHandler(this.BtnSubmit_Click);
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            this.btnCancelBottom.Click += new System.EventHandler(this.BtnCancel_Click);
            this.logoutMenuItem.Click += new System.EventHandler(this.LogoutMenuItem_Click);

            // --- Load Sample Data and Configure Grid ---
            allRecords = GetSampleData();
            ConfigureDataGridView();

            // Display all records initially
            dgvResults.DataSource = allRecords;
        }

        /// <summary>
        /// Configures the DataGridView columns to bind to the SubmissionRecord properties.
        /// </summary>
        private void ConfigureDataGridView()
        {
            dgvResults.AutoGenerateColumns = false;
            colSrNo.DataPropertyName = "SrNo";
            colSelect.DataPropertyName = "Select";
            colISN.DataPropertyName = "ISN";
            colSeqNo.DataPropertyName = "SeqNo";
            colDrugApi.DataPropertyName = "DrugAPI";
            colSubOwner.DataPropertyName = "SubOwner";
            colUUID.DataPropertyName = "UUID";
            colCurrentRoot.DataPropertyName = "CurrentRootDirName";
            colNewRoot.DataPropertyName = "NewRootDirName";
        }

        /// <summary>
        /// Handles the Search button click event.
        /// </summary>
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            // 1. Validate 'No. of Characters' input
            if (string.IsNullOrWhiteSpace(txtNoOfChars.Text))
            {
                MessageBox.Show("'No. of Characters' cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtNoOfChars.Text, out int minLength))
            {
                MessageBox.Show("Please enter a valid number for 'No. of Characters'.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Get the ISN filter text
            string isnFilter = txtISN.Text.Trim();

            // 3. Filter the data using LINQ
            IEnumerable<SubmissionRecord> filteredResults = allRecords;

            // Apply ISN filter if provided
            if (!string.IsNullOrEmpty(isnFilter))
            {
                filteredResults = filteredResults.Where(r => r.ISN.Equals(isnFilter, StringComparison.OrdinalIgnoreCase));
            }

            // Apply character length filter
            filteredResults = filteredResults.Where(r => r.CurrentRootDirName.Length > minLength);

            // 4. Update the DataGridView
            dgvResults.DataSource = filteredResults.ToList();

            if (!filteredResults.Any())
            {
                MessageBox.Show("No records found matching the specified criteria.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Handles the Submit button click event.
        /// </summary>
        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            // Get all records where the 'Select' checkbox is checked.
            var selectedRecords = ((List<SubmissionRecord>)dgvResults.DataSource)
                                  .Where(r => r.Select)
                                  .ToList();

            if (selectedRecords.Any())
            {
                string message = $"You have selected {selectedRecords.Count} record(s) to update:\n\n";
                message += string.Join("\n", selectedRecords.Select(r => $"ISN: {r.ISN}, New Name: {r.NewRootDirName}"));

                MessageBox.Show(message, "Submission Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Here you would add your actual database update logic.
            }
            else
            {
                MessageBox.Show("Please select at least one record to submit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Handles clicks for both Cancel buttons.
        /// </summary>
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            // Clear inputs and reset the grid
            txtISN.Clear();
            txtNoOfChars.Text = "25";
            dgvResults.DataSource = allRecords;
        }

        /// <summary>
        /// Handles the Logout menu item click.
        /// </summary>
        private void LogoutMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to log out?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close(); // In a real app, you would show the login form here.
            }
        }

        /// <summary>
        /// Generates a list of sample data for demonstration purposes.
        /// </summary>
        private List<SubmissionRecord> GetSampleData()
        {
            return new List<SubmissionRecord>
            {
new SubmissionRecord(11, "1000101", "0011", "drug-11", "owner-pqr", "a1b2c3d4-e5f6-7890-1234-567890abcdef", "11max-another-directory-name-with-a-long-path-to-check-limits"),
new SubmissionRecord(12, "1000102", "0012", "drug-12", "owner-xyz", "b2c3d4e5-f6a7-8901-2345-67890abcdef1", "12max-short-directory-name"),
new SubmissionRecord(13, "1000103", "0013", "drug-13", "owner-abc", "c3d4e5f6-a7b8-9012-3456-7890abcdef12", "13max-folder-name-for-dataset-alpha"),
new SubmissionRecord(14, "1000104", "0014", "drug-14", "owner-pqr", "d4e5f6a7-b8c9-0123-4567-890abcdef123", "14max-directory-name-exceeding-fifty-characters-for-a-test"),
new SubmissionRecord(15, "1000105", "0015", "drug-15", "owner-xyz", "e5f6a7b8-c9d0-1234-5678-90abcdef1234", "15max-root-submission-folder-name"),
new SubmissionRecord(16, "1000106", "0016", "drug-16", "owner-abc", "f6a7b8c9-d0e1-2345-6789-0abcdef12345", "16max-another-very-long-directory-name-that-is-used-for-testing"),
new SubmissionRecord(17, "1000107", "0017", "drug-17", "owner-pqr", "a7b8c9d0-e1f2-3456-7890-bcdef1234567", "17max-simple-folder"),
new SubmissionRecord(18, "1000108", "0018", "drug-18", "owner-xyz", "b8c9d0e1-f2a3-4567-8901-cdef12345678", "18max-directory-path-name-for-specific-module"),
new SubmissionRecord(19, "1000109", "0019", "drug-19", "owner-abc", "c9d0e1f2-a3b4-5678-9012-def123456789", "19max-data-repository-folder"),
new SubmissionRecord(20, "1000110", "0020", "drug-20", "owner-pqr", "d0e1f2a3-b4c5-6789-0123-ef1234567890", "20max-this-is-a-directory-name-of-exactly-fifty-characters-long"),
new SubmissionRecord(21, "1000111", "0021", "drug-21", "owner-xyz", "e1f2a3b4-c5d6-7890-1234-f1234567890a", "21max-another-example-of-a-directory-name-that-is-quite-long"),
new SubmissionRecord(22, "1000112", "0022", "drug-22", "owner-abc", "f2a3b4c5-d6e7-8901-2345-1234567890ab", "22max-folder-name-example"),
new SubmissionRecord(23, "1000113", "0023", "drug-23", "owner-pqr", "a3b4c5d6-e7f8-9012-3456-234567890abc", "23max-yet-another-long-directory-name-for-testing-the-limits"),
new SubmissionRecord(24, "1000114", "0024", "drug-24", "owner-xyz", "b4c5d6e7-f8a9-0123-4567-34567890abcd", "24max-short-name-dir"),
new SubmissionRecord(25, "1000115", "0025", "drug-25", "owner-abc", "c5d6e7f8-a9b0-1234-5678-4567890abcde", "25max-directory-path-name-with-numbers-12345"),
new SubmissionRecord(26, "1000116", "0026", "drug-26", "owner-pqr", "d6e7f8a9-b0c1-2345-6789-567890abcdef", "26max-final-submission-folder-name-for-this-particular-project"),
new SubmissionRecord(27, "1000117", "0027", "drug-27", "owner-xyz", "e7f8a9b0-c1d2-3456-7890-67890abcdef0", "27max-directory-name-under-40-chars"),
new SubmissionRecord(28, "1000118", "0028", "drug-28", "owner-abc", "f8a9b0c1-d2e3-4567-8901-7890abcdef01", "28max-this-is-another-directory-that-has-a-very-long-name-indeed"),
new SubmissionRecord(29, "1000119", "0029", "drug-29", "owner-pqr", "a9b0c1d2-e3f4-5678-9012-890abcdef012", "29max-archive-folder-name"),
new SubmissionRecord(30, "1000120", "0030", "drug-30", "owner-xyz", "b0c1d2e3-f4a5-6789-0123-90abcdef0123", "30max-last-directory-name-in-this-long-sample-data-list")  };
        }
    }
}