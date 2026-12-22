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

            byte[] buffer = new byte[1024];

            while (!IsAwaitingReset)
            {
                EndPoint remote = new IPEndPoint(IPAddress.Any, 0);

                try
                {
                    SocketReceiveFromResult result = await UDPListenerSocket.ReceiveFromAsync(buffer, SocketFlags.None, remote, ServerCTS.Token);

                    string msg = UTF8Encoding.UTF8.GetString(buffer, 0, result.ReceivedBytes);

                    if (msg == "HELLO")
                    {
                        byte[] response = UTF8Encoding.UTF8.GetBytes("HELLOREPLY");

                        await UDPListenerSocket.SendToAsync(response, SocketFlags.None, result.RemoteEndPoint, ServerCTS.Token);
                    }
                }
                catch { break; }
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
