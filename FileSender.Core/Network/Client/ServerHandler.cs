using FileSender.Core.Client;

namespace FileSender.Core.Network.Client
{
    public class ServerHandler
    {
        private static object SyncObject = new object();
        private static ServerHandler _SH { get; set; } = new ServerHandler();
        public static ServerHandler SH
        {
            get { return _SH; } 
        }

        private List<Connection> Servers = new List<Connection>();
        public List<Connection> GetServerList()
        {
            return Servers;
        }
        public void AddServer(Connection conn)
        {
            lock (SyncObject)
            {
                Servers.Add(conn);
            }
        }
        public void RemoveServer(Connection conn)
        {
            lock (SyncObject)
            {
                if(Servers.Contains(conn))
                    Servers.Remove(conn);
            }
        }
    }
}
