namespace RFID
{
    partial class Main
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
            this.components = new System.ComponentModel.Container();
            this.RfidPort = new System.IO.Ports.SerialPort(this.components);
            this.admin_btn = new System.Windows.Forms.Button();
            this.main_txtbox = new System.Windows.Forms.TextBox();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.admin_txtbox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // RfidPort
            // 
            this.RfidPort.BaudRate = 19200;
            this.RfidPort.PortName = "COM3";
            this.RfidPort.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.RfidPort_DataReceived);
            // 
            // admin_btn
            // 
            this.admin_btn.Location = new System.Drawing.Point(188, 210);
            this.admin_btn.Name = "admin_btn";
            this.admin_btn.Size = new System.Drawing.Size(250, 75);
            this.admin_btn.TabIndex = 0;
            this.admin_btn.Text = "Administrace";
            this.admin_btn.UseVisualStyleBackColor = true;
            this.admin_btn.Click += new System.EventHandler(this.admin_btn_Click);
            // 
            // main_txtbox
            // 
            this.main_txtbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.main_txtbox.Location = new System.Drawing.Point(12, 82);
            this.main_txtbox.Name = "main_txtbox";
            this.main_txtbox.ReadOnly = true;
            this.main_txtbox.Size = new System.Drawing.Size(602, 39);
            this.main_txtbox.TabIndex = 1;
            // 
            // timer
            // 
            this.timer.Interval = 5000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // admin_txtbox
            // 
            this.admin_txtbox.Enabled = false;
            this.admin_txtbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.admin_txtbox.Location = new System.Drawing.Point(12, 165);
            this.admin_txtbox.Name = "admin_txtbox";
            this.admin_txtbox.ReadOnly = true;
            this.admin_txtbox.Size = new System.Drawing.Size(602, 39);
            this.admin_txtbox.TabIndex = 2;
            this.admin_txtbox.Visible = false;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(626, 297);
            this.Controls.Add(this.admin_txtbox);
            this.Controls.Add(this.main_txtbox);
            this.Controls.Add(this.admin_btn);
            this.Name = "Main";
            this.Text = "Main";
            this.Load += new System.EventHandler(this.Main_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button admin_btn;
        public System.IO.Ports.SerialPort RfidPort;
        private System.Windows.Forms.TextBox main_txtbox;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.TextBox admin_txtbox;
    }
}

