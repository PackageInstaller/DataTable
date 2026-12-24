namespace FrameSync.Network.Utils
{
	public class DnsUtils
	{
		public const string TAG = "DnsUtils";

		public static string[] GetHostByName(string hostNameOrAddress)
		{
			IPAddress address = null;
			if (IPAddress.TryParse(hostNameOrAddress, out address))
			{
				return new string[1] { address.ToString() };
			}
			IPAddress[] array = null;
			try
			{
				array = Dns.GetHostAddresses(hostNameOrAddress);
			}
			catch (Exception)
			{
			}
			if (array != null && array.Length != 0)
			{
				string[] array2 = new string[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = array[i].ToString();
				}
				return array2;
			}
			return new string[0];
		}

		public static IPAddress[] GetHostAddresses(string hostNameOrAddress)
		{
			string[] hostByName = GetHostByName(hostNameOrAddress);
			if (hostByName == null || hostByName.Length == 0)
			{
				return new IPAddress[0];
			}
			List<IPAddress> list = new List<IPAddress>();
			for (int i = 0; i < hostByName.Length; i++)
			{
				IPAddress address = null;
				if (IPAddress.TryParse(hostByName[i], out address))
				{
					list.Add(address);
				}
			}
			return list.ToArray();
		}

		public static string[] GetUrlWithIP(string url)
		{
			Debuger.Log("DnsUtils", "GetUrlWithIP() old url=" + url);
			UrlUtils.SplitUrl(url, out var head, out var host, out var port, out var path);
			string[] hostByName = GetHostByName(host);
			if (hostByName == null || hostByName.Length == 0)
			{
				Debuger.Log("DnsUtils", "GetUrlWithIP() domain cannot be parse! new url=" + url);
				return new string[1] { url };
			}
			Debuger.Log("DnsUtils", "GetUrlWithIP() Can Parse Total " + hostByName.Length + " url!");
			string[] array = new string[hostByName.Length];
			for (int i = 0; i < hostByName.Length; i++)
			{
				if (string.IsNullOrEmpty(port))
				{
					array[i] = head + hostByName[i] + path;
				}
				else
				{
					array[i] = head + hostByName[i] + ":" + port + path;
				}
				Debuger.Log("DnsUtils", "GetUrlWithIP() new url[" + (i + 1) + "]=" + array[i]);
			}
			return array;
		}
	}
}
