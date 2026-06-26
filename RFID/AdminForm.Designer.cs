namespace RFID
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Main_tabControl = new System.Windows.Forms.TabControl();
            this.customers_TabPage = new System.Windows.Forms.TabPage();
            this.add_cust_rdbtn = new System.Windows.Forms.RadioButton();
            this.edit_cust_rdbtn = new System.Windows.Forms.RadioButton();
            this.delete_cust_rdbtn = new System.Windows.Forms.RadioButton();
            this.confirm_cust_btn = new System.Windows.Forms.Button();
            this.customers_dgv = new System.Windows.Forms.DataGridView();
            this.IdColCust = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NameColCust = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RfidColCust = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UidColCust = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PinColCust = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreditColCust = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TypeColCust = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subs_TabPage = new System.Windows.Forms.TabPage();
            this.add_subs_rdbtn = new System.Windows.Forms.RadioButton();
            this.edit_subs_rdbtn = new System.Windows.Forms.RadioButton();
            this.delete_subs_rdbtn = new System.Windows.Forms.RadioButton();
            this.confirm_subs_btn = new System.Windows.Forms.Button();
            this.subs_dgv = new System.Windows.Forms.DataGridView();
            this.IdColSubs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TypeColSubs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EntryMinCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EntryMaxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PricePerHourCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.log_TabPage = new System.Windows.Forms.TabPage();
            this.log_dgv = new System.Windows.Forms.DataGridView();
            this.IdColLog = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RFIDColLog = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ActionColLog = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColLog = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsInsideColLog = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CredColLog = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.Main_tabControl.SuspendLayout();
            this.customers_TabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.customers_dgv)).BeginInit();
            this.subs_TabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.subs_dgv)).BeginInit();
            this.log_TabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.log_dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // Main_tabControl
            // 
            this.Main_tabControl.Controls.Add(this.customers_TabPage);
            this.Main_tabControl.Controls.Add(this.subs_TabPage);
            this.Main_tabControl.Controls.Add(this.log_TabPage);
            this.Main_tabControl.Location = new System.Drawing.Point(7, 5);
            this.Main_tabControl.Name = "Main_tabControl";
            this.Main_tabControl.SelectedIndex = 0;
            this.Main_tabControl.Size = new System.Drawing.Size(1260, 667);
            this.Main_tabControl.TabIndex = 1;
            this.Main_tabControl.Selected += new System.Windows.Forms.TabControlEventHandler(this.Main_tabControl_Selected);
            // 
            // customers_TabPage
            // 
            this.customers_TabPage.Controls.Add(this.textBox1);
            this.customers_TabPage.Controls.Add(this.add_cust_rdbtn);
            this.customers_TabPage.Controls.Add(this.edit_cust_rdbtn);
            this.customers_TabPage.Controls.Add(this.delete_cust_rdbtn);
            this.customers_TabPage.Controls.Add(this.confirm_cust_btn);
            this.customers_TabPage.Controls.Add(this.customers_dgv);
            this.customers_TabPage.Location = new System.Drawing.Point(4, 29);
            this.customers_TabPage.Name = "customers_TabPage";
            this.customers_TabPage.Padding = new System.Windows.Forms.Padding(3);
            this.customers_TabPage.Size = new System.Drawing.Size(1252, 634);
            this.customers_TabPage.TabIndex = 1;
            this.customers_TabPage.Text = "Customers";
            this.customers_TabPage.UseVisualStyleBackColor = true;
            // 
            // add_cust_rdbtn
            // 
            this.add_cust_rdbtn.AutoSize = true;
            this.add_cust_rdbtn.Location = new System.Drawing.Point(0, 552);
            this.add_cust_rdbtn.Name = "add_cust_rdbtn";
            this.add_cust_rdbtn.Size = new System.Drawing.Size(75, 24);
            this.add_cust_rdbtn.TabIndex = 4;
            this.add_cust_rdbtn.TabStop = true;
            this.add_cust_rdbtn.Text = "Přidat";
            this.add_cust_rdbtn.UseVisualStyleBackColor = true;
            // 
            // edit_cust_rdbtn
            // 
            this.edit_cust_rdbtn.AutoSize = true;
            this.edit_cust_rdbtn.Location = new System.Drawing.Point(1, 580);
            this.edit_cust_rdbtn.Name = "edit_cust_rdbtn";
            this.edit_cust_rdbtn.Size = new System.Drawing.Size(84, 24);
            this.edit_cust_rdbtn.TabIndex = 3;
            this.edit_cust_rdbtn.TabStop = true;
            this.edit_cust_rdbtn.Text = "Upravit";
            this.edit_cust_rdbtn.UseVisualStyleBackColor = true;
            // 
            // delete_cust_rdbtn
            // 
            this.delete_cust_rdbtn.AutoSize = true;
            this.delete_cust_rdbtn.Location = new System.Drawing.Point(1, 608);
            this.delete_cust_rdbtn.Name = "delete_cust_rdbtn";
            this.delete_cust_rdbtn.Size = new System.Drawing.Size(89, 24);
            this.delete_cust_rdbtn.TabIndex = 2;
            this.delete_cust_rdbtn.TabStop = true;
            this.delete_cust_rdbtn.Text = "Smazat";
            this.delete_cust_rdbtn.UseVisualStyleBackColor = true;
            // 
            // confirm_cust_btn
            // 
            this.confirm_cust_btn.Location = new System.Drawing.Point(1077, 554);
            this.confirm_cust_btn.Name = "confirm_cust_btn";
            this.confirm_cust_btn.Size = new System.Drawing.Size(172, 76);
            this.confirm_cust_btn.TabIndex = 1;
            this.confirm_cust_btn.Text = "Potvrdit";
            this.confirm_cust_btn.UseVisualStyleBackColor = true;
            // 
            // customers_dgv
            // 
            this.customers_dgv.AllowUserToAddRows = false;
            this.customers_dgv.AllowUserToDeleteRows = false;
            this.customers_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.customers_dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdColCust,
            this.NameColCust,
            this.RfidColCust,
            this.UidColCust,
            this.PinColCust,
            this.CreditColCust,
            this.TypeColCust});
            this.customers_dgv.Location = new System.Drawing.Point(4, 2);
            this.customers_dgv.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.customers_dgv.Name = "customers_dgv";
            this.customers_dgv.ReadOnly = true;
            this.customers_dgv.RowHeadersWidth = 62;
            this.customers_dgv.Size = new System.Drawing.Size(1244, 549);
            this.customers_dgv.TabIndex = 0;
            // 
            // IdColCust
            // 
            this.IdColCust.DataPropertyName = "Id";
            this.IdColCust.HeaderText = "Id";
            this.IdColCust.MinimumWidth = 8;
            this.IdColCust.Name = "IdColCust";
            this.IdColCust.ReadOnly = true;
            this.IdColCust.Visible = false;
            this.IdColCust.Width = 150;
            // 
            // NameColCust
            // 
            this.NameColCust.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NameColCust.DataPropertyName = "Name";
            this.NameColCust.HeaderText = "Jméno";
            this.NameColCust.MinimumWidth = 8;
            this.NameColCust.Name = "NameColCust";
            this.NameColCust.ReadOnly = true;
            // 
            // RfidColCust
            // 
            this.RfidColCust.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.RfidColCust.DataPropertyName = "RFID";
            this.RfidColCust.HeaderText = "RFID";
            this.RfidColCust.MinimumWidth = 8;
            this.RfidColCust.Name = "RfidColCust";
            this.RfidColCust.ReadOnly = true;
            // 
            // UidColCust
            // 
            this.UidColCust.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.UidColCust.DataPropertyName = "UID";
            this.UidColCust.HeaderText = "UID";
            this.UidColCust.MinimumWidth = 8;
            this.UidColCust.Name = "UidColCust";
            this.UidColCust.ReadOnly = true;
            // 
            // PinColCust
            // 
            this.PinColCust.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.PinColCust.DataPropertyName = "PIN";
            this.PinColCust.HeaderText = "PIN";
            this.PinColCust.MinimumWidth = 8;
            this.PinColCust.Name = "PinColCust";
            this.PinColCust.ReadOnly = true;
            // 
            // CreditColCust
            // 
            this.CreditColCust.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CreditColCust.DataPropertyName = "Credit";
            this.CreditColCust.HeaderText = "Kredit";
            this.CreditColCust.MinimumWidth = 8;
            this.CreditColCust.Name = "CreditColCust";
            this.CreditColCust.ReadOnly = true;
            // 
            // TypeColCust
            // 
            this.TypeColCust.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TypeColCust.DataPropertyName = "Type";
            this.TypeColCust.HeaderText = "Subscription";
            this.TypeColCust.MinimumWidth = 8;
            this.TypeColCust.Name = "TypeColCust";
            this.TypeColCust.ReadOnly = true;
            // 
            // subs_TabPage
            // 
            this.subs_TabPage.Controls.Add(this.add_subs_rdbtn);
            this.subs_TabPage.Controls.Add(this.edit_subs_rdbtn);
            this.subs_TabPage.Controls.Add(this.delete_subs_rdbtn);
            this.subs_TabPage.Controls.Add(this.confirm_subs_btn);
            this.subs_TabPage.Controls.Add(this.subs_dgv);
            this.subs_TabPage.Location = new System.Drawing.Point(4, 29);
            this.subs_TabPage.Name = "subs_TabPage";
            this.subs_TabPage.Size = new System.Drawing.Size(1252, 634);
            this.subs_TabPage.TabIndex = 3;
            this.subs_TabPage.Text = "Subscriptions";
            this.subs_TabPage.UseVisualStyleBackColor = true;
            // 
            // add_subs_rdbtn
            // 
            this.add_subs_rdbtn.AutoSize = true;
            this.add_subs_rdbtn.Location = new System.Drawing.Point(5, 551);
            this.add_subs_rdbtn.Name = "add_subs_rdbtn";
            this.add_subs_rdbtn.Size = new System.Drawing.Size(75, 24);
            this.add_subs_rdbtn.TabIndex = 8;
            this.add_subs_rdbtn.TabStop = true;
            this.add_subs_rdbtn.Text = "Přidat";
            this.add_subs_rdbtn.UseVisualStyleBackColor = true;
            // 
            // edit_subs_rdbtn
            // 
            this.edit_subs_rdbtn.AutoSize = true;
            this.edit_subs_rdbtn.Location = new System.Drawing.Point(6, 577);
            this.edit_subs_rdbtn.Name = "edit_subs_rdbtn";
            this.edit_subs_rdbtn.Size = new System.Drawing.Size(84, 24);
            this.edit_subs_rdbtn.TabIndex = 7;
            this.edit_subs_rdbtn.TabStop = true;
            this.edit_subs_rdbtn.Text = "Upravit";
            this.edit_subs_rdbtn.UseVisualStyleBackColor = true;
            // 
            // delete_subs_rdbtn
            // 
            this.delete_subs_rdbtn.AutoSize = true;
            this.delete_subs_rdbtn.Location = new System.Drawing.Point(6, 607);
            this.delete_subs_rdbtn.Name = "delete_subs_rdbtn";
            this.delete_subs_rdbtn.Size = new System.Drawing.Size(89, 24);
            this.delete_subs_rdbtn.TabIndex = 6;
            this.delete_subs_rdbtn.TabStop = true;
            this.delete_subs_rdbtn.Text = "Smazat";
            this.delete_subs_rdbtn.UseVisualStyleBackColor = true;
            // 
            // confirm_subs_btn
            // 
            this.confirm_subs_btn.Location = new System.Drawing.Point(1076, 555);
            this.confirm_subs_btn.Name = "confirm_subs_btn";
            this.confirm_subs_btn.Size = new System.Drawing.Size(172, 76);
            this.confirm_subs_btn.TabIndex = 5;
            this.confirm_subs_btn.Text = "Potvrdit";
            this.confirm_subs_btn.UseVisualStyleBackColor = true;
            // 
            // subs_dgv
            // 
            this.subs_dgv.AllowUserToAddRows = false;
            this.subs_dgv.AllowUserToDeleteRows = false;
            this.subs_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.subs_dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdColSubs,
            this.TypeColSubs,
            this.EntryMinCol,
            this.EntryMaxCol,
            this.PricePerHourCol});
            this.subs_dgv.Location = new System.Drawing.Point(4, 5);
            this.subs_dgv.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.subs_dgv.Name = "subs_dgv";
            this.subs_dgv.ReadOnly = true;
            this.subs_dgv.RowHeadersWidth = 62;
            this.subs_dgv.Size = new System.Drawing.Size(1244, 542);
            this.subs_dgv.TabIndex = 0;
            // 
            // IdColSubs
            // 
            this.IdColSubs.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.IdColSubs.DataPropertyName = "Id";
            this.IdColSubs.HeaderText = "Id";
            this.IdColSubs.MinimumWidth = 8;
            this.IdColSubs.Name = "IdColSubs";
            this.IdColSubs.ReadOnly = true;
            this.IdColSubs.Visible = false;
            // 
            // TypeColSubs
            // 
            this.TypeColSubs.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TypeColSubs.DataPropertyName = "Type";
            this.TypeColSubs.HeaderText = "Typ předplatného";
            this.TypeColSubs.MinimumWidth = 8;
            this.TypeColSubs.Name = "TypeColSubs";
            this.TypeColSubs.ReadOnly = true;
            // 
            // EntryMinCol
            // 
            this.EntryMinCol.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.EntryMinCol.DataPropertyName = "EntryMin";
            this.EntryMinCol.HeaderText = "Minimální doba vstupu";
            this.EntryMinCol.MinimumWidth = 8;
            this.EntryMinCol.Name = "EntryMinCol";
            this.EntryMinCol.ReadOnly = true;
            // 
            // EntryMaxCol
            // 
            this.EntryMaxCol.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.EntryMaxCol.DataPropertyName = "EntryMax";
            this.EntryMaxCol.HeaderText = "Maximální doba vstupu";
            this.EntryMaxCol.MinimumWidth = 8;
            this.EntryMaxCol.Name = "EntryMaxCol";
            this.EntryMaxCol.ReadOnly = true;
            // 
            // PricePerHourCol
            // 
            this.PricePerHourCol.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.PricePerHourCol.DataPropertyName = "PricePerHour";
            this.PricePerHourCol.HeaderText = "Cena na hodinu";
            this.PricePerHourCol.MinimumWidth = 8;
            this.PricePerHourCol.Name = "PricePerHourCol";
            this.PricePerHourCol.ReadOnly = true;
            // 
            // log_TabPage
            // 
            this.log_TabPage.Controls.Add(this.log_dgv);
            this.log_TabPage.Location = new System.Drawing.Point(4, 29);
            this.log_TabPage.Name = "log_TabPage";
            this.log_TabPage.Padding = new System.Windows.Forms.Padding(3);
            this.log_TabPage.Size = new System.Drawing.Size(1252, 634);
            this.log_TabPage.TabIndex = 0;
            this.log_TabPage.Text = "Log";
            this.log_TabPage.UseVisualStyleBackColor = true;
            // 
            // log_dgv
            // 
            this.log_dgv.AllowUserToAddRows = false;
            this.log_dgv.AllowUserToDeleteRows = false;
            this.log_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.log_dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdColLog,
            this.RFIDColLog,
            this.ActionColLog,
            this.TimeColLog,
            this.IsInsideColLog,
            this.CredColLog});
            this.log_dgv.Location = new System.Drawing.Point(4, 3);
            this.log_dgv.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.log_dgv.Name = "log_dgv";
            this.log_dgv.ReadOnly = true;
            this.log_dgv.RowHeadersWidth = 62;
            this.log_dgv.Size = new System.Drawing.Size(1241, 626);
            this.log_dgv.TabIndex = 1;
            this.log_dgv.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.log_dgv_CellFormatting);
            // 
            // IdColLog
            // 
            this.IdColLog.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.IdColLog.DataPropertyName = "Id";
            this.IdColLog.HeaderText = "Id";
            this.IdColLog.MinimumWidth = 8;
            this.IdColLog.Name = "IdColLog";
            this.IdColLog.ReadOnly = true;
            this.IdColLog.Visible = false;
            // 
            // RFIDColLog
            // 
            this.RFIDColLog.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.RFIDColLog.DataPropertyName = "RFID";
            this.RFIDColLog.HeaderText = "RFID";
            this.RFIDColLog.MinimumWidth = 8;
            this.RFIDColLog.Name = "RFIDColLog";
            this.RFIDColLog.ReadOnly = true;
            // 
            // ActionColLog
            // 
            this.ActionColLog.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ActionColLog.DataPropertyName = "Action";
            this.ActionColLog.HeaderText = "Akce";
            this.ActionColLog.MinimumWidth = 8;
            this.ActionColLog.Name = "ActionColLog";
            this.ActionColLog.ReadOnly = true;
            // 
            // TimeColLog
            // 
            this.TimeColLog.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TimeColLog.DataPropertyName = "DateTime";
            this.TimeColLog.HeaderText = "Čas";
            this.TimeColLog.MinimumWidth = 8;
            this.TimeColLog.Name = "TimeColLog";
            this.TimeColLog.ReadOnly = true;
            // 
            // IsInsideColLog
            // 
            this.IsInsideColLog.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.IsInsideColLog.DataPropertyName = "IsInside";
            this.IsInsideColLog.HeaderText = "V budově";
            this.IsInsideColLog.MinimumWidth = 8;
            this.IsInsideColLog.Name = "IsInsideColLog";
            this.IsInsideColLog.ReadOnly = true;
            // 
            // CredColLog
            // 
            this.CredColLog.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CredColLog.DataPropertyName = "CreditAtAction";
            this.CredColLog.HeaderText = "Kredity v čase vykonání";
            this.CredColLog.MinimumWidth = 8;
            this.CredColLog.Name = "CredColLog";
            this.CredColLog.ReadOnly = true;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(108, 593);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(182, 35);
            this.textBox1.TabIndex = 5;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1271, 675);
            this.Controls.Add(this.Main_tabControl);
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            this.Main_tabControl.ResumeLayout(false);
            this.customers_TabPage.ResumeLayout(false);
            this.customers_TabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.customers_dgv)).EndInit();
            this.subs_TabPage.ResumeLayout(false);
            this.subs_TabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.subs_dgv)).EndInit();
            this.log_TabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.log_dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl Main_tabControl;
        private System.Windows.Forms.TabPage customers_TabPage;
        private System.Windows.Forms.DataGridView customers_dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdColCust;
        private System.Windows.Forms.DataGridViewTextBoxColumn NameColCust;
        private System.Windows.Forms.DataGridViewTextBoxColumn RfidColCust;
        private System.Windows.Forms.DataGridViewTextBoxColumn UidColCust;
        private System.Windows.Forms.DataGridViewTextBoxColumn PinColCust;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreditColCust;
        private System.Windows.Forms.DataGridViewTextBoxColumn TypeColCust;
        private System.Windows.Forms.TabPage subs_TabPage;
        private System.Windows.Forms.DataGridView subs_dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdColSubs;
        private System.Windows.Forms.DataGridViewTextBoxColumn TypeColSubs;
        private System.Windows.Forms.DataGridViewTextBoxColumn EntryMinCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn EntryMaxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn PricePerHourCol;
        private System.Windows.Forms.TabPage log_TabPage;
        private System.Windows.Forms.DataGridView log_dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdColLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn RFIDColLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn ActionColLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsInsideColLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn CredColLog;
        private System.Windows.Forms.Button confirm_cust_btn;
        private System.Windows.Forms.RadioButton add_cust_rdbtn;
        private System.Windows.Forms.RadioButton edit_cust_rdbtn;
        private System.Windows.Forms.RadioButton delete_cust_rdbtn;
        private System.Windows.Forms.RadioButton add_subs_rdbtn;
        private System.Windows.Forms.RadioButton edit_subs_rdbtn;
        private System.Windows.Forms.RadioButton delete_subs_rdbtn;
        private System.Windows.Forms.Button confirm_subs_btn;
        private System.Windows.Forms.TextBox textBox1;
    }
}