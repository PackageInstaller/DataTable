using System;
using System.Net.NetworkInformation;
using System.Text;
using NetProtocol.Enum;

namespace IQIGame.Onigao.GamePlay;

public static class DeviceInfoUtil
{
	public static ClientType GetClientType()
	{
		return ClientType.Android;
	}

	public static string GetMacAddress()
	{
		string text = "";
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if (networkInterface.Description == "en0")
			{
				text = networkInterface.GetPhysicalAddress().ToString();
				break;
			}
			text = networkInterface.GetPhysicalAddress().ToString();
			if (text != "")
			{
				break;
			}
		}
		return text;
	}

	public static string GetMacAddressFormat()
	{
		string macAddress = GetMacAddress();
		if ("".Equals(macAddress))
		{
			return "Unknown";
		}
		if (macAddress.Length != 12)
		{
			throw new ArgumentException("Invalid MAC Address length mac = " + macAddress);
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < macAddress.Length; i += 2)
		{
			if (i > 0)
			{
				stringBuilder.Append("-");
			}
			stringBuilder.Append(macAddress.get_Chars(i));
			stringBuilder.Append(macAddress.get_Chars(i + 1));
		}
		return stringBuilder.ToString();
	}
}
