namespace FrameSync.Network.Utils
{
	public class NetUtils
	{
		public static bool GetIsNetworkAvailable()
		{
			return NetworkInterface.GetIsNetworkAvailable();
		}

		public static int GetAvaliablePort()
		{
			int result = 0;
			try
			{
				Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
				socket.Bind(new IPEndPoint(IPAddress.Any, 0));
				result = (socket.LocalEndPoint as IPEndPoint).Port;
				socket.Close();
			}
			catch (Exception)
			{
			}
			return result;
		}
	}
}
