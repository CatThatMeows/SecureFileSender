namespace FileSenderWinApp.Forms.Client
{
    public partial class ClientSchedules : Form
    {
        public ClientSchedules()
        {
            InitializeComponent();
        }

        private void ClientSchedules_Load(object sender, EventArgs e)
        {
            foreach (Schedule item in Schedule.GetSchedules())
            {
                ListViewItem LVI = new ListViewItem(item.ExecuteAfter.ToString());
                LVI.SubItems.Add(item.FileToDownload.FileName);
                LVI.SubItems.Add(item.FileToDownload.FileSize.ToString());
                LVI.Tag = item;
                schedulesLV.Items.Add(LVI);
            }
        }

        private void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in schedulesLV.SelectedItems)
            {
                Schedule.RemoveFromSchedules((Schedule)item.Tag);
                item.Remove();
            }
        }
    }
}
