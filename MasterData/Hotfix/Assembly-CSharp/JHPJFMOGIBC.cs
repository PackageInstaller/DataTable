using System;
using System.Net;
using System.Net.Sockets;

public static class JHPJFMOGIBC
{
	public static IPAddress DMPICIMAGNL(string MLGKMFOMFLP)
	{
		if (!IPAddress.TryParse(MLGKMFOMFLP, out var address))
		{
			try
			{
				IPAddress[] hostAddresses = Dns.GetHostAddresses(MLGKMFOMFLP);
				IPAddress[] array = hostAddresses;
				foreach (IPAddress iPAddress in array)
				{
					if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
					{
						address = iPAddress;
						break;
					}
				}
				if (address == null && hostAddresses.Length != 0)
				{
					address = hostAddresses[0];
				}
			}
			catch (Exception value)
			{
				Console.WriteLine(value);
			}
		}
		return address;
	}
}
