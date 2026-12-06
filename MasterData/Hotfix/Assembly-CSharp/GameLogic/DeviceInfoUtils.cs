using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using UnityEngine;

namespace GameLogic;

public class DeviceInfoUtils
{
	[Serializable]
	public class DeviceInfo
	{
		public bool EnableReYun;

		public string DeviceID;

		public string IDFA;

		public string IDFV;

		public string IMEI0;

		public string IMEI1;

		public string MEID;

		public string AndroidID;

		public string OAID;

		public string Mac;

		public string OS;

		public string OSVersion;

		public string DeviceMode;

		public string PackageName;

		public string AppVersion;

		public string ReYunLibVersion;

		public string ReYunAppID;

		public override string ToString()
		{
			return JsonUtility.ToJson(this);
		}

		public void RefreshAll()
		{
			EnableReYun = isReYunEnabled();
			DeviceID = wrapInfo(GetDeviceID());
			IDFA = wrapInfo(GetIDFA());
			IDFV = wrapInfo(GetIDFV());
			GetIMEI(out var _, out var imei2, out var meid);
			IMEI0 = wrapInfo(DeviceID);
			IMEI1 = wrapInfo(imei2);
			MEID = wrapInfo(meid);
			AndroidID = wrapInfo(GetAndroidID());
			OAID = wrapInfo(GetOAID());
			Mac = wrapInfo(GetMacAddress());
			OS = wrapInfo(GetOSType());
			OSVersion = wrapInfo(GetOSVersion());
			DeviceMode = wrapInfo(GetDeviceModel());
			PackageName = wrapInfo(GetPackageName());
			AppVersion = wrapInfo(GetAppVersion());
			ReYunLibVersion = wrapInfo(reYunLibVersion());
			ReYunAppID = SDKBridge.GetReYunAppID();
		}
	}

	public enum AddressType
	{
		IPV4,
		IPV6
	}

	private static DeviceInfo _deviceInfo;

	public static DeviceInfo GetDeviceInfo()
	{
		if (_deviceInfo == null)
		{
			_deviceInfo = new DeviceInfo();
		}
		return _deviceInfo;
	}

	public static string GetDeviceID()
	{
		return SystemInfo.deviceUniqueIdentifier;
	}

	public static string GetIDFA()
	{
		return string.Empty;
	}

	public static string GetIDFV()
	{
		return string.Empty;
	}

	public static void GetIMEI(out string imei0, out string imei1, out string meid)
	{
		imei0 = string.Empty;
		imei1 = string.Empty;
		meid = string.Empty;
		try
		{
			using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			using AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			using AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getSystemService", new object[1] { "phone" });
			imei0 = androidJavaObject2.Call<string>("getImei", new object[1] { 0 });
			imei1 = androidJavaObject2.Call<string>("getImei", new object[1] { 1 });
			meid = androidJavaObject2.Call<string>("getMeid", Array.Empty<object>());
		}
		catch (Exception ex)
		{
			Debug.LogError("get IMEI exception:" + ex.Message);
		}
	}

	public static string GetAndroidID()
	{
		string result = string.Empty;
		try
		{
			using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			using AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			using AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getContentResolver", Array.Empty<object>());
			using AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.provider.Settings$Secure");
			result = androidJavaClass2.CallStatic<string>("getString", new object[2] { androidJavaObject2, "android_id" });
		}
		catch (Exception ex)
		{
			Debug.LogError("get android id exception:" + ex.Message);
		}
		return result;
	}

	public static string GetOAID()
	{
		return string.Empty;
	}

	public static string GetMacAddress()
	{
		List<string> mACList = GetMACList(OperationalStatus.Up, isAppendName: false);
		if (mACList.Count <= 0)
		{
			return string.Empty;
		}
		return mACList.get_Item(0);
	}

	public static string GetDeviceModel()
	{
		return SystemInfo.deviceModel;
	}

	public static string GetOSType()
	{
		string operatingSystem = SystemInfo.operatingSystem;
		if (string.IsNullOrEmpty(operatingSystem) || operatingSystem.ToLower().Contains("android"))
		{
			return "Android";
		}
		return operatingSystem;
	}

	public static string GetOSVersion()
	{
		string operatingSystem = SystemInfo.operatingSystem;
		if (string.IsNullOrEmpty(operatingSystem))
		{
			return string.Empty;
		}
		string[] array = operatingSystem.Split(" ");
		int num = 0;
		string[] array2 = array;
		foreach (string obj in array2)
		{
			num++;
			if (obj == "OS")
			{
				break;
			}
		}
		if (array.Length < num + 1)
		{
			return operatingSystem;
		}
		return array[num];
	}

	public static string GetPackageName()
	{
		return Application.identifier;
	}

	public static string GetAppVersion()
	{
		return Application.version;
	}

	public static List<string> GetMACList(OperationalStatus operationalStatus = OperationalStatus.Up, bool isAppendName = true)
	{
		List<string> list = new List<string>();
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		if (allNetworkInterfaces.Length != 0)
		{
			NetworkInterface[] array = allNetworkInterfaces;
			foreach (NetworkInterface networkInterface in array)
			{
				if ((networkInterface.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 || networkInterface.NetworkInterfaceType == NetworkInterfaceType.Ethernet) && networkInterface.OperationalStatus == operationalStatus)
				{
					string item = (isAppendName ? (networkInterface.GetPhysicalAddress().ToString() + "(" + networkInterface.Name + ")") : networkInterface.GetPhysicalAddress().ToString());
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static string GetLocalIP(AddressType addressType)
	{
		if (addressType == AddressType.IPV6 && !Socket.OSSupportsIPv6)
		{
			return string.Empty;
		}
		string result = string.Empty;
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if ((networkInterface.NetworkInterfaceType != NetworkInterfaceType.Wireless80211 && networkInterface.NetworkInterfaceType != NetworkInterfaceType.Ethernet) || networkInterface.OperationalStatus != OperationalStatus.Up)
			{
				continue;
			}
			foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
			{
				switch (addressType)
				{
				case AddressType.IPV4:
					if (unicastAddress.Address.AddressFamily != AddressFamily.InterNetwork)
					{
						break;
					}
					result = unicastAddress.Address.ToString();
					goto end_IL_00a8;
				case AddressType.IPV6:
					if (unicastAddress.Address.AddressFamily != AddressFamily.InterNetworkV6)
					{
						break;
					}
					result = unicastAddress.Address.ToString();
					goto end_IL_00a8;
				}
				continue;
				end_IL_00a8:
				break;
			}
		}
		return result;
	}

	private static string wrapInfo(string info)
	{
		if (string.IsNullOrEmpty(info))
		{
			return string.Empty;
		}
		return info;
	}

	private static bool isReYunEnabled()
	{
		return true;
	}

	private static string reYunLibVersion()
	{
		return "1.9.8";
	}
}
