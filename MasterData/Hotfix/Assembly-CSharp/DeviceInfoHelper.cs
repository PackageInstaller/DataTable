using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using CommonFrameWork;
using GF2.SDK;
using LogEngine;
using MICASDK;
using UnityEngine;

public static class DeviceInfoHelper
{
	private const string COMPEIIFNAM = "UniqueUserID";

	private const string MNIOPBCNHCP = "ReportStepId";

	private static string Distinct_Id = "";

	public static int KBPLNNPKJOA()
	{
		if (Singlet<PlatformLoginManager>.Instance == null || Singlet<PlatformLoginManager>.Instance.AccountAgent == null)
		{
			return -1;
		}
		if (!int.TryParse(Singleton<ResUpdateSys>.Instance.CFOBDNNBOLE(), out var result))
		{
			LoggerHelper.Error("[Oss] GetLoginType 解析失败!");
		}
		return result;
	}

	public static int PJNICFICPHG()
	{
		return PlayerPrefs.GetInt("ReportStepId", 0);
	}

	public static void SetDistinctId(string distinctId)
	{
		Distinct_Id = distinctId;
	}

	public static string GetAdId()
	{
		string reYunChannelId = Singlet<PlatformLoginManager>.Instance.GetReYunChannelId();
		if (!string.IsNullOrEmpty(reYunChannelId))
		{
			return reYunChannelId;
		}
		return Singlet<PlatformLoginManager>.Instance.GetADChannelID;
	}

	public static string DFPBMLKLCAE()
	{
		string deviceUniqueIdentifier = SystemInfo.deviceUniqueIdentifier;
		if (deviceUniqueIdentifier == null)
		{
			LoggerHelper.Error("[Oss] deviceUniqueId is null!");
			return string.Empty;
		}
		return deviceUniqueIdentifier;
	}

	public static uint JNLELPCELBP()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string JEHODBFAAKM()
	{
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if ((networkInterface.NetworkInterfaceType != NetworkInterfaceType.Wireless80211 && networkInterface.NetworkInterfaceType != NetworkInterfaceType.Ethernet) || networkInterface.OperationalStatus != OperationalStatus.Up)
			{
				continue;
			}
			foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
			{
				if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetworkV6)
				{
					return unicastAddress.Address.ToString();
				}
			}
		}
		return string.Empty;
	}

	public static string LBFLPKNJEMJ()
	{
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if ((networkInterface.NetworkInterfaceType != NetworkInterfaceType.Wireless80211 && networkInterface.NetworkInterfaceType != NetworkInterfaceType.Ethernet) || networkInterface.OperationalStatus != OperationalStatus.Up)
			{
				continue;
			}
			foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
			{
				if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork)
				{
					return unicastAddress.Address.ToString();
				}
			}
		}
		return string.Empty;
	}

	public static string LJELDKAEJJP()
	{
		IPAddress[] hostAddresses = Dns.GetHostAddresses(Dns.GetHostName());
		foreach (IPAddress iPAddress in hostAddresses)
		{
			if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
			{
				return iPAddress.ToString();
			}
		}
		return string.Empty;
	}

	public static void HAHCLBPJOAP(int IHCHOJFOAAJ)
	{
		PlayerPrefs.SetInt("ReportStepId", IHCHOJFOAAJ);
	}

	public static string IFENLAAKPHF()
	{
		return Singlet<PlatformLoginManager>.Instance.GetReYunChannelId();
	}

	public static string GDDHNDNBKNC()
	{
		if (PlayerPrefs.HasKey("UniqueUserID"))
		{
			return PlayerPrefs.GetString("UniqueUserID");
		}
		string text = "";
		try
		{
			text = FLPJHMMKIIJ() + "_" + DFPBMLKLCAE() + "_" + GetAdId() + "_" + KBPLNNPKJOA() + "_" + IFENLAAKPHF() + "_" + LPJPBCOKCLP() + "_" + JNLELPCELBP() + "_" + SystemInfo.deviceUniqueIdentifier + "_" + SystemInfo.deviceName + "_" + DateTime.Now.Ticks + "_" + UnityEngine.Random.Range(0, 1000000) + "_" + Guid.NewGuid().ToString();
		}
		catch (Exception)
		{
			text = SystemInfo.deviceUniqueIdentifier + "_" + SystemInfo.deviceName + "_" + DateTime.Now.Ticks + "_" + UnityEngine.Random.Range(0, 1000000);
		}
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			MD5 mD = MD5.Create();
			byte[] bytes = Encoding.ASCII.GetBytes(text);
			byte[] array = mD.ComputeHash(bytes);
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("X2"));
			}
			PlayerPrefs.SetString("UniqueUserID", stringBuilder.ToString());
			PlayerPrefs.Save();
		}
		catch (Exception)
		{
			PlayerPrefs.SetString("UniqueUserID", text);
			PlayerPrefs.Save();
			return text;
		}
		return stringBuilder.ToString();
	}

	public static string GetDistinctId()
	{
		return Distinct_Id;
	}

	public static string FLPJHMMKIIJ()
	{
		if (string.IsNullOrEmpty(SystemInfo.operatingSystem))
		{
			LoggerHelper.Error("[Oss] 获取不到当前设备的operatingSystemName");
			return string.Empty;
		}
		return SystemInfo.operatingSystem;
	}

	public static string LPJPBCOKCLP()
	{
		if (Application.isEditor)
		{
			return string.Empty;
		}
		if (PBJBNHDKNFH.DHAHANAGPJP() != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			return string.Empty;
		}
		string deviceModel = SystemInfo.deviceModel;
		if (string.IsNullOrEmpty(deviceModel))
		{
			LoggerHelper.Error("[Oss] 获取手机机型名失败！");
			return string.Empty;
		}
		deviceModel = deviceModel.Replace("\"", "");
		return deviceModel.Replace("\v", "");
	}
}
