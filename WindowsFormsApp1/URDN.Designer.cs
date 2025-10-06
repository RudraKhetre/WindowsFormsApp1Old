namespace WindowsFormsApp1
{
    partial class URDN
    {
        private System.ComponentModel.IContainer components = null;

        // --- Existing Controls ---
        private System.Windows.Forms.Label lblISN;
        private System.Windows.Forms.TextBox txtISN;
        private System.Windows.Forms.Label lblNoOfChars;
        private System.Windows.Forms.TextBox txtNoOfChars;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblSearchResult;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem loginUserMenu;
        private System.Windows.Forms.ToolStripMenuItem logoutMenuItem;

        // --- Added Controls ---
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnCancelBottom;
        private System.Windows.Forms.Panel pnlPagination; // Placeholder for pagination controls
        private System.Windows.Forms.DataGridViewTextBoxColumn colSrNo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colISN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSeqNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDrugApi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubOwner;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUUID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurrentRoot;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNewRoot;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblISN = new System.Windows.Forms.Label();
            this.txtISN = new System.Windows.Forms.TextBox();
            this.lblNoOfChars = new System.Windows.Forms.Label();
            this.txtNoOfChars = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblSearchResult = new System.Windows.Forms.Label();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.colSrNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colISN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSeqNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDrugApi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubOwner = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUUID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCurrentRoot = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNewRoot = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblVersion = new System.Windows.Forms.Label();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.loginUserMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnCancelBottom = new System.Windows.Forms.Button();
            this.pnlPagination = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblISN
            // 
            this.lblISN.AutoSize = true;
            this.lblISN.Location = new System.Drawing.Point(28, 55);
            this.lblISN.Name = "lblISN";
            this.lblISN.Size = new System.Drawing.Size(141, 13);
            this.lblISN.TabIndex = 0;
            this.lblISN.Text = "Internal Submission Number:";
            // 
            // txtISN
            // 
            this.txtISN.Location = new System.Drawing.Point(175, 52);
            this.txtISN.Name = "txtISN";
            this.txtISN.Size = new System.Drawing.Size(175, 20);
            this.txtISN.TabIndex = 1;
            // 
            // lblNoOfChars
            // 
            this.lblNoOfChars.AutoSize = true;
            this.lblNoOfChars.Location = new System.Drawing.Point(28, 85);
            this.lblNoOfChars.Name = "lblNoOfChars";
            this.lblNoOfChars.Size = new System.Drawing.Size(93, 13);
            this.lblNoOfChars.TabIndex = 2;
            this.lblNoOfChars.Text = "No. of Characters:";
            // 
            // txtNoOfChars
            // 
            this.txtNoOfChars.Location = new System.Drawing.Point(175, 82);
            this.txtNoOfChars.MaxLength = 2;
            this.txtNoOfChars.Name = "txtNoOfChars";
            this.txtNoOfChars.Size = new System.Drawing.Size(50, 20);
            this.txtNoOfChars.TabIndex = 3;
            this.txtNoOfChars.Text = "25";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(240, 78);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 28);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gold;
            this.btnCancel.Location = new System.Drawing.Point(325, 78);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 28);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // lblSearchResult
            // 
            this.lblSearchResult.AutoSize = true;
            this.lblSearchResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchResult.Location = new System.Drawing.Point(28, 125);
            this.lblSearchResult.Name = "lblSearchResult";
            this.lblSearchResult.Size = new System.Drawing.Size(91, 13);
            this.lblSearchResult.TabIndex = 6;
            this.lblSearchResult.Text = "Search Result:";
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSrNo,
            this.colSelect,
            this.colISN,
            this.colSeqNo,
            this.colDrugApi,
            this.colSubOwner,
            this.colUUID,
            this.colCurrentRoot,
            this.colNewRoot});
            this.dgvResults.Location = new System.Drawing.Point(31, 150);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.Size = new System.Drawing.Size(1124, 280);
            this.dgvResults.TabIndex = 7;
            // 
            // colSrNo
            // 
            this.colSrNo.HeaderText = "Sr. No.";
            this.colSrNo.Name = "colSrNo";
            this.colSrNo.ReadOnly = true;
            this.colSrNo.Width = 50;
            // 
            // colSelect
            // 
            this.colSelect.HeaderText = "Select";
            this.colSelect.Name = "colSelect";
            this.colSelect.Width = 50;
            // 
            // colISN
            // 
            this.colISN.HeaderText = "ISN";
            this.colISN.Name = "colISN";
            this.colISN.ReadOnly = true;
            this.colISN.Width = 70;
            // 
            // colSeqNo
            // 
            this.colSeqNo.HeaderText = "Seq No.";
            this.colSeqNo.Name = "colSeqNo";
            this.colSeqNo.ReadOnly = true;
            this.colSeqNo.Width = 60;
            // 
            // colDrugApi
            // 
            this.colDrugApi.HeaderText = "Drug/API";
            this.colDrugApi.Name = "colDrugApi";
            this.colDrugApi.ReadOnly = true;
            this.colDrugApi.Width = 80;
            // 
            // colSubOwner
            // 
            this.colSubOwner.HeaderText = "Sub Owner";
            this.colSubOwner.Name = "colSubOwner";
            this.colSubOwner.ReadOnly = true;
            // 
            // colUUID
            // 
            this.colUUID.HeaderText = "UUID";
            this.colUUID.Name = "colUUID";
            this.colUUID.ReadOnly = true;
            this.colUUID.Width = 220;
            // 
            // colCurrentRoot
            // 
            this.colCurrentRoot.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCurrentRoot.HeaderText = "Current Root Directory Name";
            this.colCurrentRoot.Name = "colCurrentRoot";
            this.colCurrentRoot.ReadOnly = true;
            // 
            // colNewRoot
            // 
            this.colNewRoot.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colNewRoot.HeaderText = "New Root Directory Name";
            this.colNewRoot.Name = "colNewRoot";
            // 
            // lblVersion
            // 
            this.lblVersion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVersion.AutoSize = true;
            this.lblVersion.Location = new System.Drawing.Point(1075, 30);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(77, 13);
            this.lblVersion.TabIndex = 8;
            this.lblVersion.Text = "Version: V1-1A";
            // 
            // menuStrip
            // 
            this.menuStrip.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.menuStrip.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loginUserMenu});
            this.menuStrip.Location = new System.Drawing.Point(951, 27);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(108, 24);
            this.menuStrip.TabIndex = 9;
            this.menuStrip.Text = "menuStrip1";
            // 
            // loginUserMenu
            // 
            this.loginUserMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.logoutMenuItem});
            this.loginUserMenu.Name = "loginUserMenu";
            this.loginUserMenu.Size = new System.Drawing.Size(100, 20);
            this.loginUserMenu.Text = "Login User: abc";
            // 
            // logoutMenuItem
            // 
            this.logoutMenuItem.Name = "logoutMenuItem";
            this.logoutMenuItem.Size = new System.Drawing.Size(180, 22);
            this.logoutMenuItem.Text = "Log Out";
            // 
            // btnSubmit
            // 
            this.btnSubmit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSubmit.BackColor = System.Drawing.Color.LightGreen;
            this.btnSubmit.Location = new System.Drawing.Point(475, 480);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(90, 35);
            this.btnSubmit.TabIndex = 11;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            // 
            // btnCancelBottom
            // 
            this.btnCancelBottom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancelBottom.BackColor = System.Drawing.Color.Gold;
            this.btnCancelBottom.Location = new System.Drawing.Point(585, 480);
            this.btnCancelBottom.Name = "btnCancelBottom";
            this.btnCancelBottom.Size = new System.Drawing.Size(90, 35);
            this.btnCancelBottom.TabIndex = 12;
            this.btnCancelBottom.Text = "Cancel";
            this.btnCancelBottom.UseVisualStyleBackColor = false;
            // 
            // pnlPagination
            // 
            this.pnlPagination.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPagination.Location = new System.Drawing.Point(31, 436);
            this.pnlPagination.Name = "pnlPagination";
            this.pnlPagination.Size = new System.Drawing.Size(1124, 30);
            this.pnlPagination.TabIndex = 10;
            // 
            // URDN
            // 
            this.ClientSize = new System.Drawing.Size(1184, 541);
            this.Controls.Add(this.btnCancelBottom);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.pnlPagination);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.lblSearchResult);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtNoOfChars);
            this.Controls.Add(this.lblNoOfChars);
            this.Controls.Add(this.txtISN);
            this.Controls.Add(this.lblISN);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "URDN";
            this.Text = "Update Root Directory Name";
            this.Load += new System.EventHandler(this.URDN_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
    }
}