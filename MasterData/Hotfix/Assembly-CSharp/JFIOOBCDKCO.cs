using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using UnityEngine;

public class JFIOOBCDKCO
{
	[CompilerGenerated]
	private string JGCMOKMEIHH__BackingField = "127.0.0.1";

	[CompilerGenerated]
	private int OLKKPDPBMPN__BackingField = 9527;

	[CompilerGenerated]
	private int OHALCMAILMP__BackingField;

	[CompilerGenerated]
	private string GGNOKLILMJL__BackingField = "%date [%thread] %-5level %logger - %message%newline";

	[CompilerGenerated]
	private string CPBPGLNJKGD__BackingField = "GF2.LoDebug.CombatLogProxy";

	public string ABOCPIFMHND
	{
		[CompilerGenerated]
		get
		{
			return JGCMOKMEIHH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JGCMOKMEIHH__BackingField = value;
		}
	}

	public int AKCMMLJKDCL
	{
		[CompilerGenerated]
		get
		{
			return OLKKPDPBMPN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLKKPDPBMPN__BackingField = value;
		}
	}

	public int NAFIAPOHMDH
	{
		[CompilerGenerated]
		get
		{
			return OHALCMAILMP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OHALCMAILMP__BackingField = value;
		}
	}

	public string HPLEBFCHHBP
	{
		[CompilerGenerated]
		get
		{
			return GGNOKLILMJL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGNOKLILMJL__BackingField = value;
		}
	}

	public string IGLHKNPINBB
	{
		[CompilerGenerated]
		get
		{
			return CPBPGLNJKGD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPBPGLNJKGD__BackingField = value;
		}
	}

	public static JFIOOBCDKCO MCJIKJFDIIN(string HGKJHPPGJMA)
	{
		JFIOOBCDKCO jFIOOBCDKCO = new JFIOOBCDKCO();
		try
		{
			jFIOOBCDKCO.AKCMMLJKDCL = DebugCenter.Instance.CombatUDPPort;
			jFIOOBCDKCO.NAFIAPOHMDH = DebugCenter.Instance.CombatWebSocketPort;
			jFIOOBCDKCO.ABOCPIFMHND = GBJOGKNDAFP(jFIOOBCDKCO.AKCMMLJKDCL - 1);
			Debug.Log($"[CombatLogConfig] 来源=DebugCenter  目标={jFIOOBCDKCO.ABOCPIFMHND}:{jFIOOBCDKCO.AKCMMLJKDCL}");
			return jFIOOBCDKCO;
		}
		catch (Exception)
		{
		}
		Debug.LogWarning($"[CombatLogConfig] 来源=默认硬编码  目标={jFIOOBCDKCO.ABOCPIFMHND}:{jFIOOBCDKCO.AKCMMLJKDCL}");
		return jFIOOBCDKCO;
	}

	private JFIOOBCDKCO()
	{
	}

	public static string EJBBFDLHCMD()
	{
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if (networkInterface.OperationalStatus != OperationalStatus.Up || networkInterface.NetworkInterfaceType == NetworkInterfaceType.Loopback)
			{
				continue;
			}
			foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
			{
				if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork)
				{
					string result = unicastAddress.Address.ToString();
					if (!IPAddress.IsLoopback(unicastAddress.Address))
					{
						return result;
					}
				}
			}
		}
		return string.Empty;
	}

	private static string JKDLLCINJED(XmlNode NMMILDIJDLE, string PIPJLKJDBMA, string ILCDJPJKMIA)
	{
		XmlNode xmlNode = NMMILDIJDLE.SelectSingleNode(PIPJLKJDBMA);
		if (xmlNode?.Attributes?.get_ItemOf("value") != null)
		{
			return xmlNode.Attributes.get_ItemOf("value").Value;
		}
		return ILCDJPJKMIA;
	}

	private static string GBJOGKNDAFP(int ADCBBHDOPAJ, int GPEKDPMCNEO = 2000)
	{
		try
		{
			using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
			socket.EnableBroadcast = true;
			socket.ReceiveTimeout = GPEKDPMCNEO;
			socket.Bind(new IPEndPoint(IPAddress.Any, 0));
			byte[] bytes = Encoding.UTF8.GetBytes("COMBAT_LOGGER_DISCOVER");
			socket.SendTo(bytes, new IPEndPoint(IPAddress.Broadcast, ADCBBHDOPAJ));
			byte[] buffer = new byte[64];
			EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
			socket.ReceiveFrom(buffer, ref remoteEP);
			string text = ((IPEndPoint)remoteEP).Address.ToString();
			Debug.Log($"[CombatLogConfig] 自动发现接收端 IP: {text}:{ADCBBHDOPAJ + 1}");
			return text;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CombatLogConfig] 自动发现失败（" + ex.Message + "），回退 127.0.0.1");
			return "127.0.0.1";
		}
	}
}
