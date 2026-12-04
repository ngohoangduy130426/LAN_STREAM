namespace LAN_STREAM
{
    partial class ChatServer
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
            this.panelServer = new System.Windows.Forms.Panel();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.cbMic = new System.Windows.Forms.ComboBox();
            this.lbMic = new System.Windows.Forms.Label();
            this.cbVideoSource = new System.Windows.Forms.ComboBox();
            this.lbNguon = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lbPort = new System.Windows.Forms.Label();
            this.lbIP = new System.Windows.Forms.Label();
            this.panelVideo = new System.Windows.Forms.Panel();
            this.lbStatusLeft = new System.Windows.Forms.Label();
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbClientCount = new System.Windows.Forms.Label();
            this.dgvClients = new System.Windows.Forms.DataGridView();
            this.columnSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnIP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbKetNoi = new System.Windows.Forms.Label();
            this.panelServer.SuspendLayout();
            this.panelVideo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            this.SuspendLayout();
            // 
            // panelServer
            // 
            this.panelServer.BackColor = System.Drawing.Color.LightGray;
            this.panelServer.Controls.Add(this.btnStop);
            this.panelServer.Controls.Add(this.btnStart);
            this.panelServer.Controls.Add(this.cbMic);
            this.panelServer.Controls.Add(this.lbMic);
            this.panelServer.Controls.Add(this.cbVideoSource);
            this.panelServer.Controls.Add(this.lbNguon);
            this.panelServer.Controls.Add(this.txtPort);
            this.panelServer.Controls.Add(this.lbPort);
            this.panelServer.Controls.Add(this.lbIP);
            this.panelServer.Location = new System.Drawing.Point(3, 2);
            this.panelServer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelServer.Name = "panelServer";
            this.panelServer.Size = new System.Drawing.Size(964, 54);
            this.panelServer.TabIndex = 0;
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.RosyBrown;
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(878, 15);
            this.btnStop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(84, 30);
            this.btnStop.TabIndex = 8;
            this.btnStop.Text = "■ Dừng";
            this.btnStop.UseVisualStyleBackColor = false;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnStart.Location = new System.Drawing.Point(760, 15);
            this.btnStart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(116, 30);
            this.btnStart.TabIndex = 7;
            this.btnStart.Text = "▶ Bắt đầu phát";
            this.btnStart.UseVisualStyleBackColor = false;
            // 
            // cbMic
            // 
            this.cbMic.FormattingEnabled = true;
            this.cbMic.Location = new System.Drawing.Point(647, 19);
            this.cbMic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbMic.Name = "cbMic";
            this.cbMic.Size = new System.Drawing.Size(108, 24);
            this.cbMic.TabIndex = 6;
            // 
            // lbMic
            // 
            this.lbMic.AutoSize = true;
            this.lbMic.Location = new System.Drawing.Point(609, 22);
            this.lbMic.Name = "lbMic";
            this.lbMic.Size = new System.Drawing.Size(31, 16);
            this.lbMic.TabIndex = 5;
            this.lbMic.Text = "Mic:";
            // 
            // cbVideoSource
            // 
            this.cbVideoSource.FormattingEnabled = true;
            this.cbVideoSource.Location = new System.Drawing.Point(423, 18);
            this.cbVideoSource.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbVideoSource.Name = "cbVideoSource";
            this.cbVideoSource.Size = new System.Drawing.Size(181, 24);
            this.cbVideoSource.TabIndex = 4;
            // 
            // lbNguon
            // 
            this.lbNguon.AutoSize = true;
            this.lbNguon.Location = new System.Drawing.Point(340, 22);
            this.lbNguon.Name = "lbNguon";
            this.lbNguon.Size = new System.Drawing.Size(80, 16);
            this.lbNguon.TabIndex = 3;
            this.lbNguon.Text = "Nguồn Hình:";
            this.lbNguon.Click += new System.EventHandler(this.lbNguon_Click);
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(255, 19);
            this.txtPort.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(80, 22);
            this.txtPort.TabIndex = 2;
            this.txtPort.Text = "8888";
            // 
            // lbPort
            // 
            this.lbPort.AutoSize = true;
            this.lbPort.Location = new System.Drawing.Point(212, 22);
            this.lbPort.Name = "lbPort";
            this.lbPort.Size = new System.Drawing.Size(34, 16);
            this.lbPort.TabIndex = 1;
            this.lbPort.Text = "Port:";
            // 
            // lbIP
            // 
            this.lbIP.AutoSize = true;
            this.lbIP.Location = new System.Drawing.Point(3, 22);
            this.lbIP.Name = "lbIP";
            this.lbIP.Size = new System.Drawing.Size(54, 16);
            this.lbIP.TabIndex = 0;
            this.lbIP.Text = "IP LAN: ";
            // 
            // panelVideo
            // 
            this.panelVideo.Controls.Add(this.lbStatusLeft);
            this.panelVideo.Controls.Add(this.picPreview);
            this.panelVideo.Location = new System.Drawing.Point(3, 62);
            this.panelVideo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelVideo.Name = "panelVideo";
            this.panelVideo.Size = new System.Drawing.Size(623, 401);
            this.panelVideo.TabIndex = 1;
            // 
            // lbStatusLeft
            // 
            this.lbStatusLeft.AutoSize = true;
            this.lbStatusLeft.Location = new System.Drawing.Point(8, 374);
            this.lbStatusLeft.Name = "lbStatusLeft";
            this.lbStatusLeft.Size = new System.Drawing.Size(181, 16);
            this.lbStatusLeft.TabIndex = 1;
            this.lbStatusLeft.Text = "FPS: 0 | Trạng thái: Chưa phát";
            this.lbStatusLeft.Click += new System.EventHandler(this.label1_Click);
            // 
            // picPreview
            // 
            this.picPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.picPreview.Location = new System.Drawing.Point(3, 2);
            this.picPreview.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(618, 359);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.TabIndex = 0;
            this.picPreview.TabStop = false;
            this.picPreview.Click += new System.EventHandler(this.picPreview_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lbClientCount);
            this.panel1.Controls.Add(this.dgvClients);
            this.panel1.Controls.Add(this.lbKetNoi);
            this.panel1.Location = new System.Drawing.Point(631, 62);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(336, 401);
            this.panel1.TabIndex = 2;
            // 
            // lbClientCount
            // 
            this.lbClientCount.AutoSize = true;
            this.lbClientCount.Location = new System.Drawing.Point(3, 374);
            this.lbClientCount.Name = "lbClientCount";
            this.lbClientCount.Size = new System.Drawing.Size(73, 16);
            this.lbClientCount.TabIndex = 2;
            this.lbClientCount.Text = "Số Client: 0";
            // 
            // dgvClients
            // 
            this.dgvClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnSTT,
            this.columnIP,
            this.columnTrangThai});
            this.dgvClients.Location = new System.Drawing.Point(6, 22);
            this.dgvClients.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvClients.Name = "dgvClients";
            this.dgvClients.RowHeadersVisible = false;
            this.dgvClients.RowHeadersWidth = 62;
            this.dgvClients.RowTemplate.Height = 28;
            this.dgvClients.Size = new System.Drawing.Size(322, 340);
            this.dgvClients.TabIndex = 1;
            // 
            // columnSTT
            // 
            this.columnSTT.HeaderText = "STT";
            this.columnSTT.MinimumWidth = 8;
            this.columnSTT.Name = "columnSTT";
            this.columnSTT.Width = 40;
            // 
            // columnIP
            // 
            this.columnIP.HeaderText = "IP/Port";
            this.columnIP.MinimumWidth = 8;
            this.columnIP.Name = "columnIP";
            this.columnIP.Width = 130;
            // 
            // columnTrangThai
            // 
            this.columnTrangThai.HeaderText = "Trạng Thái ";
            this.columnTrangThai.MinimumWidth = 8;
            this.columnTrangThai.Name = "columnTrangThai";
            this.columnTrangThai.Width = 70;
            // 
            // lbKetNoi
            // 
            this.lbKetNoi.AutoSize = true;
            this.lbKetNoi.Location = new System.Drawing.Point(3, 2);
            this.lbKetNoi.Name = "lbKetNoi";
            this.lbKetNoi.Size = new System.Drawing.Size(183, 16);
            this.lbKetNoi.TabIndex = 0;
            this.lbKetNoi.Text = "Danh sách Client đang kết nối";
            // 
            // ChatServer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 472);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelVideo);
            this.Controls.Add(this.panelServer);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ChatServer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Máy Phát - Server";
            this.panelServer.ResumeLayout(false);
            this.panelServer.PerformLayout();
            this.panelVideo.ResumeLayout(false);
            this.panelVideo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelServer;
        private System.Windows.Forms.Label lbNguon;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lbPort;
        private System.Windows.Forms.Label lbIP;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.ComboBox cbMic;
        private System.Windows.Forms.Label lbMic;
        private System.Windows.Forms.ComboBox cbVideoSource;
        private System.Windows.Forms.Panel panelVideo;
        private System.Windows.Forms.Label lbStatusLeft;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvClients;
        private System.Windows.Forms.Label lbKetNoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnIP;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnTrangThai;
        private System.Windows.Forms.Label lbClientCount;
    }
}

