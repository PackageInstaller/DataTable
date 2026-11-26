using System;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;

namespace UPRProfiler.Common;

public class Utils
{
	public static string PackageVersion = "0.14.2";

	private static string resourceUrl = "Assets/UPRTools/Resources/";

	public static string ResourceUrl => resourceUrl;

	public static string UploadHost
	{
		get
		{
			if (string.IsNullOrEmpty(UPRToolSetting.Instance.customizedServer))
			{
				return "https://upr.unity.cn/api";
			}
			return "http://" + UPRToolSetting.Instance.customizedServer + "/api";
		}
	}

	public static string BrowserHost
	{
		get
		{
			if (string.IsNullOrEmpty(UPRToolSetting.Instance.customizedServer))
			{
				return "https://upr.unity.cn";
			}
			return "http://" + UPRToolSetting.Instance.customizedServer;
		}
	}

	private static string TryGetCloudProjectSettings(string propName)
	{
		Type type = (from assembly in AppDomain.CurrentDomain.GetAssemblies()
			from type2 in assembly.GetTypes()
			let type = type2
			where type.Name == "CloudProjectSettings" && type.GetProperties().Any((PropertyInfo m) => m.Name == propName)
			select type).FirstOrDefault();
		PropertyInfo property = type.GetProperty(propName);
		if (!(property == null))
		{
			return property.GetValue(Activator.CreateInstance(type), null).ToString();
		}
		return null;
	}

	public static string GetProjectId()
	{
		string projectId = UPRToolSetting.Instance.projectId;
		if (!string.IsNullOrEmpty(projectId))
		{
			return projectId;
		}
		return TryGetCloudProjectSettings("projectId");
	}

	public static string GetIP()
	{
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if (!networkInterface.Supports(NetworkInterfaceComponent.IPv4))
			{
				continue;
			}
			UnicastIPAddressInformationCollection unicastAddresses = networkInterface.GetIPProperties().UnicastAddresses;
			if (unicastAddresses.Count <= 0)
			{
				continue;
			}
			foreach (UnicastIPAddressInformation item in unicastAddresses)
			{
				if (item.Address.AddressFamily == AddressFamily.InterNetwork)
				{
					return item.Address.ToString();
				}
			}
		}
		return null;
	}
}
