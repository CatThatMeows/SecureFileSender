namespace FileSenderWinApp.Forms
{
    public partial class TimePick : Form
    {
        public TimePick()
        {
            InitializeComponent();
            dateTimePicker.Format = DateTimePickerFormat.Custom;
            dateTimePicker.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dateTimePicker.ShowUpDown = true;
        }
    }
}
