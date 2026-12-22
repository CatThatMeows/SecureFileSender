using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace FileSender.Core.Network.Client
{
    public class Discover
    {
        private static object SyncObject = new object();

        public async Task<List<IPAddress>> ConnectDummmy()
        {
            List<IPAddress> probablyOpen = new List<IPAddress>();

            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up)
                    continue;
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                    continue;

                IPInterfaceProperties ipProps = ni.GetIPProperties();
                List<IPAddress> ips = new List<IPAddress>();

                foreach (UnicastIPAddressInformation addr in ipProps.UnicastAddresses)
                {
                    if (addr.Address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        byte[] ip = addr.Address.GetAddressBytes();

                        for (byte i = 0; i < 255; i++)
                        {
                            ip[3] = i;
                            ips.Add(new IPAddress(ip));
                        }
                    }
                }

                await Parallel.ForEachAsync(ips, new ParallelOptions { MaxDegreeOfParallelism = 100 },
                    async (ip, ct) =>
                    {
                        bool result = await TryConnect(ip, CoreSettings.CS.Port);

                        if (result)
                        {
                            lock (SyncObject)
                            {
                                probablyOpen.Add(ip);
                            }
                        }
                    });
            }

            return probablyOpen;
        }

        private async Task<bool> TryConnect(IPAddress ip, int port)
        {
            using Socket dummySocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            using CancellationTokenSource CTS = new CancellationTokenSource(400);
            return await TryValid(dummySocket, ip, port, CTS.Token);
        }

        private async Task<bool> TryValid(Socket dummySocket, IPAddress ip, int port, CancellationToken CT)
        {
            try
            {
                await dummySocket.ConnectAsync(ip, port, CT);
                await dummySocket.SendAsync(UTF8Encoding.UTF8.GetBytes("HELLO"), SocketFlags.None,CT);

                byte[] msg = new byte[64];
                int received = await dummySocket.ReceiveAsync(msg,SocketFlags.None, CT);

                return received == 10 && UTF8Encoding.UTF8.GetString(msg, 0, received) == "HELLOREPLY";
            }
            catch { return false; }
        }
    }
}
