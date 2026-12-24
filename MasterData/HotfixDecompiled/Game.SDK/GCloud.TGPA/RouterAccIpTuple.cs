namespace GCloud.TGPA
{
	public class RouterAccIpTuple
	{
		public string serverIp;

		public int serverPort;

		public string clientIp;

		public int clientPort;

		public NetProtocolType protocol;

		public RouterAccIpTuple(string serverIp, int serverPort, string clientIp, int clientPort, NetProtocolType type)
		{
			this.serverIp = serverIp;
			this.serverPort = serverPort;
			this.clientIp = clientIp;
			this.clientPort = clientPort;
			protocol = type;
		}

		public RouterAccIpTuple(string serverIp, int serverPort, NetProtocolType type)
		{
			this.serverIp = serverIp;
			this.serverPort = serverPort;
			clientIp = "";
			clientPort = 0;
			protocol = type;
		}
	}
}
