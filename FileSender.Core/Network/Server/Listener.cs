using System.Net;
using System.Net.Sockets;
using System.Text;

namespace FileSender.Core.Network.Server
{
    public class Listener
    {
        public static Listener Server { get; private set; } = new Listener();
        private Socket ServerSocket { get; set; }
        private Socket UDPListenerSocket { get; set; }
        private CancellationTokenSource ServerCTS { get; set; }
        public bool IsAwaitingReset { get; private set; } = true;

        public async Task StartDiscoveryServer(int port)
        {
            UDPListenerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            UDPListenerSocket.Bind(new IPEndPoint(IPAddress.Any, port));
            UDPListenerSocket.Listen(100);

            while (!ServerCTS.IsCancellationRequested)
            {
                Socket colombus = await UDPListenerSocket.AcceptAsync(ServerCTS.Token);
                byte[] colombusbuffer = new byte[5];
                int msgindex = 0;
                while(msgindex < 5)
                {
                    int received = await colombus.ReceiveAsync(colombusbuffer.AsMemory(msgindex, 5 - msgindex), SocketFlags.None, ServerCTS.Token);
                    if (received == 0)
                        return;

                    msgindex += received;
                }
                string msg = UTF8Encoding.UTF8.GetString(colombusbuffer, 0, 5);
                if (msg == "HELLO")
                {
                    colombus.Send(UTF8Encoding.UTF8.GetBytes("HELLOREPLY"));
                    int i = 0;
                }
            }
        }
        public async Task StartServer(int port, PacketHandler packetHandler)
        {
            if (IsAwaitingReset)
            {
                ServerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                ServerCTS = new CancellationTokenSource();
            }
            ServerSocket.Bind(new IPEndPoint(IPAddress.Any, port));
            ServerSocket.Listen(100);

            IsAwaitingReset = false;

            await Listen(packetHandler);
        }

        public async Task Stop()
        {
            await ServerCTS.CancelAsync();
            ServerSocket.Dispose();
            UDPListenerSocket.Dispose();
            IsAwaitingReset = true;
        }

        private async Task Listen(PacketHandler packetHandler)
        {
            while (!ServerCTS.IsCancellationRequested)
            {
                try
                {
                    Socket clientSocket = await ServerSocket.AcceptAsync(ServerCTS.Token);

                    ClientNode node = new ClientNode();
                    node = await node.CreateNode(clientSocket, packetHandler, ServerCTS);

                    if(node != null)
                    {
                        ClientList.CL.AddClient(node);
                        _ = node.HandleClient();
                    }                    
                }
                catch (OperationCanceledException)
                {
                    //Don
                }
            }            
        }
    }
}
