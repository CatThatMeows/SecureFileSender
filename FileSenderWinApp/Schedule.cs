using FileSender.Core.Client;
using FileSender.Core.Network.Client;
using FileSender.Core.Packets;
using FileSender.Core.UI;
using FileSenderWinApp.Forms;
using FileSenderWinApp.Forms.Client;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace FileSenderWinApp
{
    internal class Schedule
    {
        [JsonIgnore]
        private static object SyncObject = new object();
        private static List<Schedule> schedules = new List<Schedule>();
        public static List<Schedule> GetSchedules() { return schedules; }
        [JsonIgnore]
        private static System.Timers.Timer SchedulerTimer;
        public DateTime ExecuteAfter { get; set; }
        public string IP { get; set; }
        public int Port { get; set; }
        public FileData FileToDownload { get; set; }
        public string Password { get; set; } = string.Empty;
        public bool RunOnDownload { get; set; }
        public bool Executed { get; set; } = false;

        public static void InitializeSchedule()
        {
            if(File.Exists("schedules.json"))
                schedules = JsonConvert.DeserializeObject<List<Schedule>>(File.ReadAllText("schedules.json"));

            SchedulerTimer = new System.Timers.Timer();
            SchedulerTimer.Interval = 120000;
            SchedulerTimer.Elapsed += CheckSchedules;
            SchedulerTimer.AutoReset = true;
            SchedulerTimer.Enabled = true;
        }

        public Schedule(DateTime dt, string _ip, int _port, FileData _filetodownload, bool _runondownload)
        {
            ExecuteAfter = dt;
            FileToDownload = _filetodownload;
            RunOnDownload = _runondownload;
            IP = _ip;
            Port = _port;
        }

        public static void AddToSchedules(Schedule schedule) {
            lock (SyncObject)
            {
                if (schedule.FileToDownload.IsPassworded)
                {
                    PasswordInput PIF = new PasswordInput("This file is passworded. Input the password", false);
                    if (PIF.ShowDialog() == DialogResult.OK)
                    {
                        byte[] passHash = SHA512.HashData(Encoding.UTF8.GetBytes(PIF.PasswordInputFormTB.Text));
                        string passString = Convert.ToHexString(passHash);
                        schedule.Password = passString;

                        AddToListAndExportSchedule(schedule);
                    }
                }
                else
                {
                    AddToListAndExportSchedule(schedule);
                }
            }
        }
        public static void RemoveFromSchedules(Schedule schedule)
        {
            lock (SyncObject)
            {
                if (schedules.Contains(schedule))
                {
                    schedules.Remove(schedule);
                    ExportSchedules();
                }
            }
        }
        private static void AddToListAndExportSchedule(Schedule schedule)
        {
            schedules.Add(schedule);
            ExportSchedules();
        }
        private static void ExportSchedules()
        {
            lock (SyncObject)
            {
                File.WriteAllText("schedules.json", JsonConvert.SerializeObject(schedules));
            }
        }

        private static void CheckSchedules(object sender, EventArgs e)
        {
            lock (SyncObject)
            {
                for (int i = 0; i < schedules.Count; i++)
                {
                    if (schedules[i].ExecuteAfter <= DateTime.Now)
                    {
                        ExecuteScheduledTask(schedules[i]);
                    }
                }
            }
        }

        private static async void ExecuteScheduledTask(Schedule schedule)
        {
            bool canExecuteTask = false;
            foreach (Connection item in ServerHandler.SH.GetServerList())
            {
                if (item.RemoteIP == schedule.IP && item.Port == schedule.Port)
                {
                    //Client is online, we can execute the task
                    canExecuteTask = true;
                    break;
                }
            }

            if (canExecuteTask)
            {
               schedule.Executed = true;
               ExportSchedules();
               FileDownloadRequest FDR = new FileDownloadRequest(schedule.FileToDownload.ID);
               FDR.ReqPasswordHash = schedule.Password;

                FileDownloadConnection fdc = new FileDownloadConnection(schedule.FileToDownload);
                bool connected = await fdc.Connect(schedule.IP, schedule.Port, null);
                if (connected)
                {
                    if (await fdc.SendCMD(FDR))
                        await fdc.ReceiveData();
                }
            }
        }
    }
}
