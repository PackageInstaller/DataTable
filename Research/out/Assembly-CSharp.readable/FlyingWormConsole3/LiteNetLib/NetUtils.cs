using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace FlyingWormConsole3.LiteNetLib;

public static class NetUtils
{
	private static readonly List<string> IpList = new List<string>();

	public static IPEndPoint MakeEndPoint(string p1, int p2)
	{
		return new IPEndPoint(ResolveAddress(p1), p2);
	}

	public static IPAddress ResolveAddress(string p1)
	{
		if (p1 == "localhost")
		{
			return IPAddress.Loopback;
		}
		if (!IPAddress.TryParse(p1, out var address))
		{
			if (NetSocket.IPv6Support)
			{
				address = ResolveAddress(p1, AddressFamily.InterNetworkV6);
			}
			if (address == null)
			{
				address = ResolveAddress(p1, AddressFamily.InterNetwork);
			}
		}
		if (address == null)
		{
			throw new ArgumentException("Invalid address: " + p1);
		}
		return address;
	}

	public static IPAddress ResolveAddress(string p1, AddressFamily p2)
	{
		IPAddress[] addressList = Dns.GetHostEntry(p1).AddressList;
		foreach (IPAddress iPAddress in addressList)
		{
			if (iPAddress.AddressFamily == p2)
			{
				return iPAddress;
			}
		}
		return null;
	}

	public static List<string> GetLocalIpList(LocalAddrType p1)
	{
		List<string> list = new List<string>();
		GetLocalIpList(list, p1);
		return list;
	}

	public static void GetLocalIpList(IList<string> p1, LocalAddrType p2)
	{
		bool flag = (p2 & LocalAddrType.IPv4) == LocalAddrType.IPv4;
		bool flag2 = (p2 & LocalAddrType.IPv6) == LocalAddrType.IPv6;
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				if (networkInterface.NetworkInterfaceType == NetworkInterfaceType.Loopback || networkInterface.OperationalStatus != OperationalStatus.Up)
				{
					continue;
				}
				IPInterfaceProperties iPProperties = networkInterface.GetIPProperties();
				if (iPProperties.GatewayAddresses.Count == 0)
				{
					continue;
				}
				foreach (UnicastIPAddressInformation unicastAddress in iPProperties.UnicastAddresses)
				{
					IPAddress address = unicastAddress.Address;
					if ((flag && address.AddressFamily == AddressFamily.InterNetwork) || (flag2 && address.AddressFamily == AddressFamily.InterNetworkV6))
					{
						p1.Add(address.ToString());
					}
				}
			}
		}
		catch
		{
		}
		if (p1.Count == 0)
		{
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			foreach (IPAddress iPAddress in addressList)
			{
				if ((flag && iPAddress.AddressFamily == AddressFamily.InterNetwork) || (flag2 && iPAddress.AddressFamily == AddressFamily.InterNetworkV6))
				{
					p1.Add(iPAddress.ToString());
				}
			}
		}
		if (p1.Count == 0)
		{
			if (flag)
			{
				p1.Add("127.0.0.1");
			}
			if (flag2)
			{
				p1.Add("::1");
			}
		}
	}

	public static string GetLocalIp(LocalAddrType p1)
	{
		lock (IpList)
		{
			IpList.Clear();
			GetLocalIpList(IpList, p1);
			return (IpList.Count == 0) ? string.Empty : IpList.get_Item(0);
		}
	}

	internal static void PrintInterfaceInfos()
	{
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			for (int i = 0; i < allNetworkInterfaces.Length; i++)
			{
				foreach (UnicastIPAddressInformation unicastAddress in allNetworkInterfaces[i].GetIPProperties().UnicastAddresses)
				{
					if (unicastAddress.Address.AddressFamily != AddressFamily.InterNetwork)
					{
						_ = unicastAddress.Address.AddressFamily;
						_ = 23;
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	internal static int RelativeSequenceNumber(int p1, int p2)
	{
		return (p1 - p2 + 32768 + 16384) % 32768 - 16384;
	}
}
