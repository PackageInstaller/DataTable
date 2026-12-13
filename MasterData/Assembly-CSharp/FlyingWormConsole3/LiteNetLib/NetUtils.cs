using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace FlyingWormConsole3.LiteNetLib;

public static class NetUtils
{
	private static readonly List<string> IpList = new List<string>();

	public static IPEndPoint MakeEndPoint(string _1, int _1)
	{
		return new IPEndPoint(ResolveAddress(_1), _1);
	}

	public static IPAddress ResolveAddress(string _1)
	{
		if (_1 == "localhost")
		{
			return IPAddress.Loopback;
		}
		if (!IPAddress.TryParse(_1, out var address))
		{
			if (NetSocket.IPv6Support)
			{
				address = ResolveAddress(_1, AddressFamily.InterNetworkV6);
			}
			if (address == null)
			{
				address = ResolveAddress(_1, AddressFamily.InterNetwork);
			}
		}
		if (address == null)
		{
			throw new ArgumentException("Invalid address: " + _1);
		}
		return address;
	}

	public static IPAddress ResolveAddress(string _1, AddressFamily _1)
	{
		IPAddress[] addressList = Dns.GetHostEntry(_1).AddressList;
		foreach (IPAddress iPAddress in addressList)
		{
			if (iPAddress.AddressFamily == _1)
			{
				return iPAddress;
			}
		}
		return null;
	}

	public static List<string> GetLocalIpList(LocalAddrType _1)
	{
		List<string> list = new List<string>();
		GetLocalIpList(list, _1);
		return list;
	}

	public static void GetLocalIpList(IList<string> _1, LocalAddrType _1)
	{
		bool flag = (_1 & LocalAddrType.IPv4) == LocalAddrType.IPv4;
		bool flag2 = (_1 & LocalAddrType.IPv6) == LocalAddrType.IPv6;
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
						_1.Add(address.ToString());
					}
				}
			}
		}
		catch
		{
		}
		if (_1.Count == 0)
		{
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			foreach (IPAddress iPAddress in addressList)
			{
				if ((flag && iPAddress.AddressFamily == AddressFamily.InterNetwork) || (flag2 && iPAddress.AddressFamily == AddressFamily.InterNetworkV6))
				{
					_1.Add(iPAddress.ToString());
				}
			}
		}
		if (_1.Count == 0)
		{
			if (flag)
			{
				_1.Add("127.0.0.1");
			}
			if (flag2)
			{
				_1.Add("::1");
			}
		}
	}

	public static string GetLocalIp(LocalAddrType _1)
	{
		lock (IpList)
		{
			IpList.Clear();
			GetLocalIpList(IpList, _1);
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

	internal static int RelativeSequenceNumber(int _1, int _1)
	{
		return (_1 - _1 + 32768 + 16384) % 32768 - 16384;
	}
}
