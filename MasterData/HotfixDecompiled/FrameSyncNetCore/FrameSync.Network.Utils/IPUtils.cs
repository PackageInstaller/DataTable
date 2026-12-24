namespace FrameSync.Network.Utils
{
	public class IPUtils
	{
		public static bool IOS_IPv6_First = false;

		public static readonly IPAddress IP_Broadcast = new IPAddress(4294967295L);

		public static IPEndPoint IPEP_Any = new IPEndPoint(IPAddress.Any, 0);

		public static IPEndPoint IPEP_IPv6Any = new IPEndPoint(IPAddress.IPv6Any, 0);

		public static string SelfIP
		{
			get
			{
				string hostName = Dns.GetHostName();
				IPAddress[] hostAddresses = Dns.GetHostAddresses("127.0.0.1");
				return hostAddresses[0].ToString();
			}
		}

		public static string SelfIP2
		{
			get
			{
				string hostName = Dns.GetHostName();
				IPHostEntry hostEntry = Dns.GetHostEntry(hostName);
				IPAddress iPAddress = hostEntry.AddressList[0];
				return iPAddress.ToString();
			}
		}

		public static bool IsBroadcast(IPAddress ip)
		{
			if (ip.AddressFamily == AddressFamily.InterNetworkV6)
			{
				return false;
			}
			return ip.Equals(IP_Broadcast);
		}

		public static bool IsFatalException(Exception exception)
		{
			if (exception == null)
			{
				return false;
			}
			return exception is OutOfMemoryException || exception is StackOverflowException || exception is ThreadAbortException;
		}

		public static IPEndPoint GetIPEndPointAny(AddressFamily family, int port)
		{
			switch (family)
			{
			case AddressFamily.InterNetwork:
				if (port == 0)
				{
					return IPEP_Any;
				}
				return new IPEndPoint(IPAddress.Any, port);
			case AddressFamily.InterNetworkV6:
				if (port == 0)
				{
					return IPEP_IPv6Any;
				}
				return new IPEndPoint(IPAddress.IPv6Any, port);
			default:
				return null;
			}
		}

		public static IPEndPoint GetHostEndPoint(string host, int port)
		{
			IPAddress address = null;
			if (IPAddress.TryParse(host, out address))
			{
				return new IPEndPoint(address, port);
			}
			IPAddress[] hostAddresses = Dns.GetHostAddresses(host);
			if (Debuger.EnableLog)
			{
				Debuger.Log("UdpSocket.GetHostEndPoint() Dns GetHostAddresses:");
				for (int i = 0; i < hostAddresses.Length; i++)
				{
					Debuger.Log("[" + i + "] " + hostAddresses[i]?.ToString() + ", " + hostAddresses[i].AddressFamily);
				}
			}
			List<IPAddress> list = new List<IPAddress>();
			List<IPAddress> list2 = new List<IPAddress>();
			for (int j = 0; j < hostAddresses.Length; j++)
			{
				if (hostAddresses[j].AddressFamily == AddressFamily.InterNetwork)
				{
					list.Add(hostAddresses[j]);
				}
				else
				{
					list2.Add(hostAddresses[j]);
				}
			}
			if (IOS_IPv6_First)
			{
				if (list2.Count > 0)
				{
					return new IPEndPoint(list2[0], port);
				}
				if (list.Count > 0)
				{
					return new IPEndPoint(list[0], port);
				}
			}
			else
			{
				if (list.Count > 0)
				{
					return new IPEndPoint(list[0], port);
				}
				if (list2.Count > 0)
				{
					return new IPEndPoint(list2[0], port);
				}
			}
			return null;
		}

		public static long IPStr2Int(string ip)
		{
			char[] separator = new char[1] { '.' };
			string[] array = ip.Split(separator);
			return (long.Parse(array[0]) << 24) | (long.Parse(array[1]) << 16) | (long.Parse(array[2]) << 8) | long.Parse(array[3]);
		}

		public static string IPInt2Str(long ipInt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append((ipInt >> 24) & 0xFF).Append(".");
			stringBuilder.Append((ipInt >> 16) & 0xFF).Append(".");
			stringBuilder.Append((ipInt >> 8) & 0xFF).Append(".");
			stringBuilder.Append(ipInt & 0xFF);
			return stringBuilder.ToString();
		}
	}
}
