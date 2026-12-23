namespace FileSenderWinApp.Forms.Client
{
    partial class ClientSchedules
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
            components = new System.ComponentModel.Container();
            schedulesLV = new ListView();
            columnHeader = new ColumnHeader();
            fileNameToDownload = new ColumnHeader();
            fileSizeHeader = new ColumnHeader();
            schedulesContextMenuStrip = new ContextMenuStrip(components);
            removeToolStripMenuItem = new ToolStripMenuItem();
            schedulesContextMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // schedulesLV
            // 
            schedulesLV.Columns.AddRange(new ColumnHeader[] { columnHeader, fileNameToDownload, fileSizeHeader });
            schedulesLV.ContextMenuStrip = schedulesContextMenuStrip;
            schedulesLV.Dock = DockStyle.Fill;
            schedulesLV.Location = new Point(0, 0);
            schedulesLV.Name = "schedulesLV";
            schedulesLV.Size = new Size(800, 450);
            schedulesLV.TabIndex = 0;
            schedulesLV.UseCompatibleStateImageBehavior = false;
            schedulesLV.View = View.Details;
            // 
            // columnHeader
            // 
            columnHeader.Text = "Scheduled";
            columnHeader.Width = 180;
            // 
            // fileNameToDownload
            // 
            fileNameToDownload.Text = "Filename";
            fileNameToDownload.Width = 120;
            // 
            // fileSizeHeader
            // 
            fileSizeHeader.Text = "FileSize";
            fileSizeHeader.Width = 120;
            // 
            // schedulesContextMenuStrip
            // 
            schedulesContextMenuStrip.Items.AddRange(new ToolStripItem[] { removeToolStripMenuItem });
            schedulesContextMenuStrip.Name = "schedulesContextMenuStrip";
            schedulesContextMenuStrip.Size = new Size(181, 48);
            // 
            // removeToolStripMenuItem
            // 
            removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            removeToolStripMenuItem.Size = new Size(180, 22);
            removeToolStripMenuItem.Text = "Remove";
            removeToolStripMenuItem.Click += removeToolStripMenuItem_Click;
            // 
            // ClientSchedules
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(schedulesLV);
            Name = "ClientSchedules";
            Text = "ClientSchedules";
            Load += ClientSchedules_Load;
            schedulesContextMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public ListView schedulesLV;
        private ColumnHeader columnHeader;
        private ColumnHeader fileNameToDownload;
        private ColumnHeader fileSizeHeader;
        private ContextMenuStrip schedulesContextMenuStrip;
        private ToolStripMenuItem removeToolStripMenuItem;
    }
}