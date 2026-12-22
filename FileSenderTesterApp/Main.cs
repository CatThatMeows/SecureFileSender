using FileSender.Core;
using FileSender.Core.Client;
using FileSender.Core.Network;
using FileSender.Core.Packets;
using Newtonsoft.Json;
using Org.BouncyCastle.Utilities;
using System.Reflection;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FileSenderTesterApp
{
    public partial class Main : Form
    {
        private readonly object SyncObject = new object();
        private readonly PacketHandler packetHandler = new TesterClientPacketHandler();
        private TestConnection con;
        private string lastResponse = String.Empty;

        public static Dictionary<string, string> PacketTemplates = new();

        public Main()
        {
            InitializeComponent();
            sendReqBTN.Enabled = false;
            connectedLB.Text = "DISCONNECTED";
            connectedLB.ForeColor = Color.Red;
        }

        private async void connectBTN_Click(object sender, EventArgs e)
        {
            con = new TestConnection();
            bool connected = await con.Connect(IPTB.Text.Split(':')[0], int.Parse(IPTB.Text.Split(':')[1]), packetHandler);
            if (connected)
            {
                Connected();
                _ = con.ReceiveData();
            }
            else
                MessageBox.Show("Failed to connect to host.");
        }

        private void Intercept(object? sender, EventArgs e)
        {
            if (sender != null)
            {
                string input = (string)sender;
                if (lastResponse != input)
                {
                    lastResponse = input;
                    responseTB.Text = lastResponse;
                }
            }
            else
                lastResponse = "Empty response";
        }

        private void Connected()
        {
            con.OnDisconnected += OnDisconnected;
            ((TesterClientPacketHandler)packetHandler).onMessageReceived += Intercept;

            sendReqBTN.Enabled = true;
            disconnectBTN.Enabled = true;
            connectedLB.Text = "CONNECTED";
            connectedLB.ForeColor = Color.Green;
        }
        private void OnDisconnected(object? sender, EventArgs e)
        {
            if (con.OnDisconnected != null)
                con.OnDisconnected -= OnDisconnected;

            if (((TesterClientPacketHandler)packetHandler).onMessageReceived != null)
                ((TesterClientPacketHandler)packetHandler).onMessageReceived -= Intercept;

            disconnectBTN.Enabled = false;
            sendReqBTN.Enabled = false;
            connectedLB.Text = "DISCONNECTED";
            connectedLB.ForeColor = Color.Red;
        }

        private void Main_Load(object sender, EventArgs e)
        {
            PacketTemplates.Clear();
            foreach (PacketType pt in Enum.GetValues<PacketType>())
            {
                packetTypesCB.Items.Add(pt);

                Assembly asm = typeof(AuthPacket).Assembly;
                Type? type = asm.GetType($"FileSender.Core.Packets.{pt.ToString()}");

                if (type == null)
                    continue;

                FieldInfo? field = type.GetField("Template");
                string? template = field?.GetValue(null)?.ToString();

                if (template != null)
                {
                    PacketTemplates[pt.ToString()] = template;
                }
            }
        }
        private void packetTypesCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(packetTypesCB.SelectedItem.ToString()))
                requestBodyTB.Text = PacketTemplates[packetTypesCB.SelectedItem.ToString()];
        }

        private void sendReqBTN_Click(object sender, EventArgs e)
        {
            PacketType pt = (PacketType)Enum.Parse(typeof(PacketType), packetTypesCB.SelectedItem.ToString());
            string rqbody = requestBodyTB.Text;
            int packetValue = (int)packetsToSendNSB.Value;
            Task.Run(() =>
            {
                Task[] tasks = new Task[packetValue];
                for (int i = 0; i < packetValue; i++)
                {
                    tasks[i] = con.SendTestCMD(rqbody, pt);
                }
            });
        }
        private async void disconnectBTN_Click(object sender, EventArgs e)
        {
            await con.Disconnect();
        }

        private void saveBTN_Click(object sender, EventArgs e)
        {
            TestInstance ti = new TestInstance();
            ti.requestBody = requestBodyTB.Text;
            ti.sendTimes = (int)packetsToSendNSB.Value;
            ti.packetType = packetTypesCB.SelectedItem.ToString();

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "JSON Files (*.json)|*.json";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, JsonConvert.SerializeObject(ti));
                }
            }
        }

        private void loadBTN_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog opf = new OpenFileDialog())
            {
                opf.Multiselect = false;
                opf.Filter = "JSON Files (*.json)|*.json";

                if (opf.ShowDialog() == DialogResult.OK)
                {
                    TestInstance ti = JsonConvert.DeserializeObject<TestInstance>(File.ReadAllText(opf.FileName));
                    if (ti != null)
                    {
                        requestBodyTB.Text = ti.requestBody;
                        packetTypesCB.SelectedIndex = packetTypesCB.FindStringExact(ti.packetType);
                        packetsToSendNSB.Value = ti.sendTimes;
                    }
                }
            }
        }
    }
}
