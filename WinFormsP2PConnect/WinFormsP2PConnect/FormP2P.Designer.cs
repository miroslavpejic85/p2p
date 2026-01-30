namespace WinFormsP2PConnect
{
    partial class FormP2P
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            label_Idle = new AntdUI.Label();
            button_Connect = new AntdUI.Button();
            button_Paste = new AntdUI.Button();
            button_CopyLanIp = new AntdUI.Button();
            button_CopyWanIp = new AntdUI.Button();
            input_PeerIP = new AntdUI.Input();
            input_MyLanIp = new AntdUI.Input();
            input_MyWanIP = new AntdUI.Input();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tabPage5 = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            chatList1 = new AntdUI.Chat.ChatList();
            panel1 = new Panel();
            select_dspeed = new AntdUI.Select();
            label6 = new AntdUI.Label();
            label_FPS = new AntdUI.Label();
            label_FSIZE = new AntdUI.Label();
            label5 = new AntdUI.Label();
            checkbox_StreachDesktop = new AntdUI.Checkbox();
            button_Desktop = new AntdUI.Button();
            button_Send = new AntdUI.Button();
            richTextBox_Msg = new RichTextBox();
            tabPage2 = new TabPage();
            tableLayoutPanel2 = new TableLayoutPanel();
            table1 = new AntdUI.Table();
            panel2 = new AntdUI.Panel();
            button_Delete = new AntdUI.Button();
            button_Save = new AntdUI.Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage5.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            tabPage2.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(539, 433);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label_Idle);
            tabPage1.Controls.Add(button_Connect);
            tabPage1.Controls.Add(button_Paste);
            tabPage1.Controls.Add(button_CopyLanIp);
            tabPage1.Controls.Add(button_CopyWanIp);
            tabPage1.Controls.Add(input_PeerIP);
            tabPage1.Controls.Add(input_MyLanIp);
            tabPage1.Controls.Add(input_MyWanIP);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 26);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(531, 403);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "端点IP信息";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // label_Idle
            // 
            label_Idle.Dock = DockStyle.Bottom;
            label_Idle.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label_Idle.ForeColor = SystemColors.MenuHighlight;
            label_Idle.Location = new Point(3, 377);
            label_Idle.Name = "label_Idle";
            label_Idle.Size = new Size(525, 23);
            label_Idle.TabIndex = 3;
            label_Idle.Text = "等待着....";
            // 
            // button_Connect
            // 
            button_Connect.Font = new Font("微软雅黑", 20F, FontStyle.Bold);
            button_Connect.Location = new Point(114, 293);
            button_Connect.Name = "button_Connect";
            button_Connect.Size = new Size(299, 68);
            button_Connect.TabIndex = 2;
            button_Connect.Text = "连接";
            button_Connect.Type = AntdUI.TTypeMini.Success;
            button_Connect.Click += button_Connect_Click;
            // 
            // button_Paste
            // 
            button_Paste.Font = new Font("微软雅黑", 9F, FontStyle.Bold, GraphicsUnit.Point, 134);
            button_Paste.Location = new Point(386, 221);
            button_Paste.Name = "button_Paste";
            button_Paste.Size = new Size(93, 47);
            button_Paste.TabIndex = 2;
            button_Paste.Text = "粘贴";
            button_Paste.Type = AntdUI.TTypeMini.Primary;
            button_Paste.Click += button_Paste_Click;
            // 
            // button_CopyLanIp
            // 
            button_CopyLanIp.Font = new Font("微软雅黑", 9F, FontStyle.Bold, GraphicsUnit.Point, 134);
            button_CopyLanIp.Location = new Point(386, 134);
            button_CopyLanIp.Name = "button_CopyLanIp";
            button_CopyLanIp.Size = new Size(93, 47);
            button_CopyLanIp.TabIndex = 2;
            button_CopyLanIp.Text = "复制";
            button_CopyLanIp.Type = AntdUI.TTypeMini.Primary;
            button_CopyLanIp.Click += button_CopyLanIp_Click;
            // 
            // button_CopyWanIp
            // 
            button_CopyWanIp.Font = new Font("微软雅黑", 9F, FontStyle.Bold, GraphicsUnit.Point, 134);
            button_CopyWanIp.Location = new Point(386, 41);
            button_CopyWanIp.Name = "button_CopyWanIp";
            button_CopyWanIp.Size = new Size(93, 47);
            button_CopyWanIp.TabIndex = 2;
            button_CopyWanIp.Text = "复制";
            button_CopyWanIp.Type = AntdUI.TTypeMini.Primary;
            button_CopyWanIp.Click += button_CopyWanIp_Click;
            // 
            // input_PeerIP
            // 
            input_PeerIP.Font = new Font("微软雅黑", 9F);
            input_PeerIP.Location = new Point(11, 221);
            input_PeerIP.Name = "input_PeerIP";
            input_PeerIP.Size = new Size(369, 50);
            input_PeerIP.TabIndex = 1;
            input_PeerIP.WaveSize = 2;
            // 
            // input_MyLanIp
            // 
            input_MyLanIp.Font = new Font("微软雅黑", 9F);
            input_MyLanIp.Location = new Point(11, 134);
            input_MyLanIp.Name = "input_MyLanIp";
            input_MyLanIp.Size = new Size(369, 50);
            input_MyLanIp.TabIndex = 1;
            input_MyLanIp.WaveSize = 2;
            // 
            // input_MyWanIP
            // 
            input_MyWanIP.Font = new Font("微软雅黑", 9F);
            input_MyWanIP.Location = new Point(11, 41);
            input_MyWanIP.Name = "input_MyWanIP";
            input_MyWanIP.Size = new Size(369, 50);
            input_MyWanIP.TabIndex = 1;
            input_MyWanIP.WaveSize = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Goldenrod;
            label3.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label3.ForeColor = Color.White;
            label3.Location = new Point(21, 194);
            label3.Name = "label3";
            label3.Size = new Size(65, 19);
            label3.TabIndex = 0;
            label3.Text = "远程的IP";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Goldenrod;
            label2.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label2.ForeColor = Color.White;
            label2.Location = new Point(21, 103);
            label2.Name = "label2";
            label2.Size = new Size(79, 19);
            label2.TabIndex = 0;
            label2.Text = "我的内网IP";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Goldenrod;
            label1.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label1.ForeColor = Color.White;
            label1.Location = new Point(21, 16);
            label1.Name = "label1";
            label1.Size = new Size(79, 19);
            label1.TabIndex = 0;
            label1.Text = "我的外网IP";
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(tableLayoutPanel1);
            tabPage5.Location = new Point(4, 26);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(531, 403);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "连接后操作";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(chatList1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel1, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 64.3939362F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 35.60606F));
            tableLayoutPanel1.Size = new Size(525, 397);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // chatList1
            // 
            chatList1.Dock = DockStyle.Fill;
            chatList1.Location = new Point(4, 4);
            chatList1.Name = "chatList1";
            chatList1.Size = new Size(517, 247);
            chatList1.TabIndex = 1;
            chatList1.Text = "chatList1";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(select_dspeed);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label_FPS);
            panel1.Controls.Add(label_FSIZE);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(checkbox_StreachDesktop);
            panel1.Controls.Add(button_Desktop);
            panel1.Controls.Add(button_Send);
            panel1.Controls.Add(richTextBox_Msg);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(4, 258);
            panel1.Name = "panel1";
            panel1.Size = new Size(517, 135);
            panel1.TabIndex = 2;
            // 
            // select_dspeed
            // 
            select_dspeed.Items.AddRange(new object[] { "30", "50", "100", "200", "400", "800", "1000" });
            select_dspeed.Location = new Point(360, 7);
            select_dspeed.Name = "select_dspeed";
            select_dspeed.Size = new Size(128, 38);
            select_dspeed.TabIndex = 4;
            select_dspeed.SelectedIndexChanged += select_dspeed_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSizeMode = AntdUI.TAutoSize.Auto;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label6.ForeColor = Color.Goldenrod;
            label6.Location = new Point(490, 17);
            label6.Name = "label6";
            label6.Size = new Size(24, 16);
            label6.TabIndex = 3;
            label6.Text = "毫秒";
            // 
            // label_FPS
            // 
            label_FPS.AutoSizeMode = AntdUI.TAutoSize.Auto;
            label_FPS.BackColor = Color.Transparent;
            label_FPS.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label_FPS.ForeColor = Color.Goldenrod;
            label_FPS.Location = new Point(326, 76);
            label_FPS.Name = "label_FPS";
            label_FPS.Size = new Size(36, 16);
            label_FPS.TabIndex = 3;
            label_FPS.Text = "帧率：";
            // 
            // label_FSIZE
            // 
            label_FSIZE.AutoSizeMode = AntdUI.TAutoSize.Auto;
            label_FSIZE.BackColor = Color.Transparent;
            label_FSIZE.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label_FSIZE.ForeColor = Color.Goldenrod;
            label_FSIZE.Location = new Point(326, 49);
            label_FSIZE.Name = "label_FSIZE";
            label_FSIZE.Size = new Size(48, 16);
            label_FSIZE.TabIndex = 3;
            label_FSIZE.Text = "帧大小：";
            // 
            // label5
            // 
            label5.AutoSizeMode = AntdUI.TAutoSize.Auto;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label5.ForeColor = Color.Goldenrod;
            label5.Location = new Point(326, 18);
            label5.Name = "label5";
            label5.Size = new Size(36, 16);
            label5.TabIndex = 3;
            label5.Text = "延迟：";
            // 
            // checkbox_StreachDesktop
            // 
            checkbox_StreachDesktop.AutoSizeMode = AntdUI.TAutoSize.Auto;
            checkbox_StreachDesktop.Location = new Point(326, 98);
            checkbox_StreachDesktop.Name = "checkbox_StreachDesktop";
            checkbox_StreachDesktop.Size = new Size(80, 32);
            checkbox_StreachDesktop.TabIndex = 2;
            checkbox_StreachDesktop.Text = "流式桌面";
            checkbox_StreachDesktop.CheckedChanged += checkbox_StreachDesktop_CheckedChanged;
            // 
            // button_Desktop
            // 
            button_Desktop.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            button_Desktop.Location = new Point(197, 85);
            button_Desktop.Name = "button_Desktop";
            button_Desktop.Size = new Size(113, 42);
            button_Desktop.TabIndex = 1;
            button_Desktop.Text = "远程桌面";
            button_Desktop.Type = AntdUI.TTypeMini.Primary;
            button_Desktop.WaveSize = 0;
            button_Desktop.Click += button_Desktop_Click;
            // 
            // button_Send
            // 
            button_Send.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            button_Send.Location = new Point(196, 8);
            button_Send.Name = "button_Send";
            button_Send.Size = new Size(114, 47);
            button_Send.TabIndex = 1;
            button_Send.Text = "发送消息";
            button_Send.Type = AntdUI.TTypeMini.Primary;
            button_Send.WaveSize = 0;
            button_Send.Click += button_Send_Click;
            // 
            // richTextBox_Msg
            // 
            richTextBox_Msg.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox_Msg.BorderStyle = BorderStyle.FixedSingle;
            richTextBox_Msg.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            richTextBox_Msg.Location = new Point(3, 3);
            richTextBox_Msg.Name = "richTextBox_Msg";
            richTextBox_Msg.Size = new Size(188, 129);
            richTextBox_Msg.TabIndex = 0;
            richTextBox_Msg.Text = "";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tableLayoutPanel2);
            tabPage2.Location = new Point(4, 26);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(531, 403);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "服务器";
            tabPage2.ToolTipText = "用于协助网络穿透";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(table1, 0, 1);
            tableLayoutPanel2.Controls.Add(panel2, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 16.9191914F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 83.08081F));
            tableLayoutPanel2.Size = new Size(525, 397);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // table1
            // 
            table1.Dock = DockStyle.Fill;
            table1.Gap = 12;
            table1.Location = new Point(4, 71);
            table1.Name = "table1";
            table1.Size = new Size(517, 322);
            table1.TabIndex = 0;
            table1.Text = "table1";
            // 
            // panel2
            // 
            panel2.Controls.Add(button_Delete);
            panel2.Controls.Add(button_Save);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(4, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(517, 60);
            panel2.TabIndex = 1;
            panel2.Text = "panel2";
            // 
            // button_Delete
            // 
            button_Delete.Location = new Point(138, 12);
            button_Delete.Name = "button_Delete";
            button_Delete.Size = new Size(95, 36);
            button_Delete.TabIndex = 0;
            button_Delete.Text = "删除";
            button_Delete.Type = AntdUI.TTypeMini.Error;
            button_Delete.WaveSize = 0;
            button_Delete.Click += button_Delete_Click;
            // 
            // button_Save
            // 
            button_Save.Location = new Point(3, 12);
            button_Save.Name = "button_Save";
            button_Save.Size = new Size(95, 36);
            button_Save.TabIndex = 0;
            button_Save.Text = "保存";
            button_Save.Type = AntdUI.TTypeMini.Primary;
            button_Save.WaveSize = 0;
            button_Save.Click += button_Save_Click;
            // 
            // FormP2P
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(539, 433);
            Controls.Add(tabControl1);
            Name = "FormP2P";
            Text = "P2P";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage5.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label label1;
        private Label label3;
        private Label label2;
        private AntdUI.Button button_CopyWanIp;
        private AntdUI.Input input_PeerIP;
        private AntdUI.Input input_MyLanIp;
        private AntdUI.Input input_MyWanIP;
        private AntdUI.Button button_Connect;
        private AntdUI.Button button_Paste;
        private AntdUI.Button button_CopyLanIp;
        private AntdUI.Label label_Idle;
        private TabPage tabPage5;
        private TableLayoutPanel tableLayoutPanel1;
        private AntdUI.Chat.ChatList chatList1;
        private Panel panel1;
        private AntdUI.Button button_Send;
        private RichTextBox richTextBox_Msg;
        private AntdUI.Button button_Desktop;
        private AntdUI.Checkbox checkbox_StreachDesktop;
        private AntdUI.Select select_dspeed;
        private AntdUI.Label label6;
        private AntdUI.Label label_FSIZE;
        private AntdUI.Label label5;
        private AntdUI.Label label_FPS;
        private TableLayoutPanel tableLayoutPanel2;
        private AntdUI.Table table1;
        private AntdUI.Panel panel2;
        private AntdUI.Button button_Delete;
        private AntdUI.Button button_Save;
    }
}
