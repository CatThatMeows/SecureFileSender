namespace FileSenderTesterApp
{
    partial class Main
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
            connectBTN = new Button();
            IPTB = new TextBox();
            connectedLB = new Label();
            IPLB = new Label();
            responseTB = new TextBox();
            packetTypesCB = new ComboBox();
            sendReqBTN = new Button();
            requestBodyTB = new TextBox();
            inputLB = new Label();
            packetsToSendNSB = new NumericUpDown();
            label1 = new Label();
            disconnectBTN = new Button();
            saveBTN = new Button();
            loadBTN = new Button();
            ((System.ComponentModel.ISupportInitialize)packetsToSendNSB).BeginInit();
            SuspendLayout();
            // 
            // connectBTN
            // 
            connectBTN.Location = new Point(441, 49);
            connectBTN.Margin = new Padding(3, 2, 3, 2);
            connectBTN.Name = "connectBTN";
            connectBTN.Size = new Size(82, 22);
            connectBTN.TabIndex = 0;
            connectBTN.Text = "Connect";
            connectBTN.UseVisualStyleBackColor = true;
            connectBTN.Click += connectBTN_Click;
            // 
            // IPTB
            // 
            IPTB.Location = new Point(195, 49);
            IPTB.Margin = new Padding(3, 2, 3, 2);
            IPTB.Name = "IPTB";
            IPTB.Size = new Size(219, 23);
            IPTB.TabIndex = 1;
            // 
            // connectedLB
            // 
            connectedLB.AutoSize = true;
            connectedLB.Location = new Point(616, 51);
            connectedLB.Name = "connectedLB";
            connectedLB.Size = new Size(0, 15);
            connectedLB.TabIndex = 2;
            // 
            // IPLB
            // 
            IPLB.AutoSize = true;
            IPLB.Location = new Point(122, 51);
            IPLB.Name = "IPLB";
            IPLB.Size = new Size(20, 15);
            IPLB.TabIndex = 3;
            IPLB.Text = "IP:";
            // 
            // responseTB
            // 
            responseTB.Location = new Point(10, 322);
            responseTB.Margin = new Padding(3, 2, 3, 2);
            responseTB.Multiline = true;
            responseTB.Name = "responseTB";
            responseTB.Size = new Size(860, 211);
            responseTB.TabIndex = 4;
            // 
            // packetTypesCB
            // 
            packetTypesCB.FormattingEnabled = true;
            packetTypesCB.Location = new Point(195, 87);
            packetTypesCB.Margin = new Padding(3, 2, 3, 2);
            packetTypesCB.Name = "packetTypesCB";
            packetTypesCB.Size = new Size(219, 23);
            packetTypesCB.TabIndex = 5;
            packetTypesCB.SelectedIndexChanged += packetTypesCB_SelectedIndexChanged;
            // 
            // sendReqBTN
            // 
            sendReqBTN.Location = new Point(441, 87);
            sendReqBTN.Margin = new Padding(3, 2, 3, 2);
            sendReqBTN.Name = "sendReqBTN";
            sendReqBTN.Size = new Size(82, 22);
            sendReqBTN.TabIndex = 6;
            sendReqBTN.Text = "Send";
            sendReqBTN.UseVisualStyleBackColor = true;
            sendReqBTN.Click += sendReqBTN_Click;
            // 
            // requestBodyTB
            // 
            requestBodyTB.Location = new Point(195, 139);
            requestBodyTB.Margin = new Padding(3, 2, 3, 2);
            requestBodyTB.Multiline = true;
            requestBodyTB.Name = "requestBodyTB";
            requestBodyTB.ScrollBars = ScrollBars.Vertical;
            requestBodyTB.Size = new Size(539, 114);
            requestBodyTB.TabIndex = 7;
            // 
            // inputLB
            // 
            inputLB.AutoSize = true;
            inputLB.Location = new Point(53, 141);
            inputLB.Name = "inputLB";
            inputLB.Size = new Size(82, 15);
            inputLB.TabIndex = 8;
            inputLB.Text = "Request body:";
            // 
            // packetsToSendNSB
            // 
            packetsToSendNSB.Location = new Point(226, 286);
            packetsToSendNSB.Margin = new Padding(3, 2, 3, 2);
            packetsToSendNSB.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            packetsToSendNSB.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            packetsToSendNSB.Name = "packetsToSendNSB";
            packetsToSendNSB.Size = new Size(49, 23);
            packetsToSendNSB.TabIndex = 9;
            packetsToSendNSB.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 287);
            label1.Name = "label1";
            label1.Size = new Size(153, 15);
            label1.TabIndex = 10;
            label1.Text = "Number of packets to send:";
            // 
            // disconnectBTN
            // 
            disconnectBTN.Location = new Point(528, 49);
            disconnectBTN.Margin = new Padding(3, 2, 3, 2);
            disconnectBTN.Name = "disconnectBTN";
            disconnectBTN.Size = new Size(82, 22);
            disconnectBTN.TabIndex = 11;
            disconnectBTN.Text = "Disconnect";
            disconnectBTN.UseVisualStyleBackColor = true;
            disconnectBTN.Click += disconnectBTN_Click;
            // 
            // saveBTN
            // 
            saveBTN.Location = new Point(529, 87);
            saveBTN.Name = "saveBTN";
            saveBTN.Size = new Size(75, 23);
            saveBTN.TabIndex = 12;
            saveBTN.Text = "Save";
            saveBTN.UseVisualStyleBackColor = true;
            saveBTN.Click += saveBTN_Click;
            // 
            // loadBTN
            // 
            loadBTN.Location = new Point(610, 87);
            loadBTN.Name = "loadBTN";
            loadBTN.Size = new Size(75, 23);
            loadBTN.TabIndex = 13;
            loadBTN.Text = "Load";
            loadBTN.UseVisualStyleBackColor = true;
            loadBTN.Click += loadBTN_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 547);
            Controls.Add(loadBTN);
            Controls.Add(saveBTN);
            Controls.Add(disconnectBTN);
            Controls.Add(label1);
            Controls.Add(packetsToSendNSB);
            Controls.Add(inputLB);
            Controls.Add(requestBodyTB);
            Controls.Add(sendReqBTN);
            Controls.Add(packetTypesCB);
            Controls.Add(responseTB);
            Controls.Add(IPLB);
            Controls.Add(connectedLB);
            Controls.Add(IPTB);
            Controls.Add(connectBTN);
            Margin = new Padding(3, 2, 3, 2);
            MaximumSize = new Size(898, 586);
            MinimumSize = new Size(898, 586);
            Name = "Main";
            Text = "FileSender Tester App";
            Load += Main_Load;
            ((System.ComponentModel.ISupportInitialize)packetsToSendNSB).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button connectBTN;
        private TextBox IPTB;
        public Label connectedLB;
        private Label IPLB;
        private TextBox responseTB;
        private ComboBox packetTypesCB;
        private Button sendReqBTN;
        private TextBox requestBodyTB;
        private Label inputLB;
        private NumericUpDown packetsToSendNSB;
        private Label label1;
        private Button disconnectBTN;
        private Button saveBTN;
        private Button loadBTN;
    }
}
