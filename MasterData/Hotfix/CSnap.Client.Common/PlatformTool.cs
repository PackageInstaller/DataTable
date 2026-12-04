using System;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using UnityEngine;

public abstract class PlatformTool
{
	private static PlatformTool _instance;

	protected string _platform = "";

	protected string _os = "";

	protected string _osName = "";

	protected string _osVersion = "";

	protected string _deviceName = "";

	protected string _deviceId = "";

	protected string _deviceModel = "";

	protected string _ip = "";

	protected string _packageName = "";

	protected string _appVersion = "";

	protected int _timeZone;

	protected string _oaid = "";

	protected string _androidId = "";

	protected string _idfa = "";

	public static PlatformTool Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PlatformToolAndroid();
			}
			return _instance;
		}
	}

	public virtual string GetPlatform()
	{
		if (_platform.Length == 0)
		{
			_platform = Application.platform.ToString();
		}
		return _platform;
	}

	public virtual string GetDeviceName()
	{
		if (_deviceName.Length == 0)
		{
			_deviceName = SystemInfo.deviceName;
		}
		return _deviceName;
	}

	public virtual string GetDeviceId()
	{
		if (_deviceId.Length == 0)
		{
			_deviceId = SystemInfo.deviceUniqueIdentifier;
		}
		return _deviceId;
	}

	public virtual string GetOS()
	{
		if (_os.Length == 0)
		{
			_os = SystemInfo.operatingSystem;
		}
		return _os;
	}

	public virtual string GetOSVersion()
	{
		if (_osVersion.Length == 0)
		{
			string[] array = SystemInfo.operatingSystem.Split(' ');
			if (array.Length > 2)
			{
				string text = "";
				for (int i = 2; i < array.Length; i++)
				{
					text = $"{text} {array[i]}";
				}
				_osVersion = text;
			}
		}
		return _osVersion;
	}

	public virtual string GetOSName()
	{
		if (_osName.Length == 0)
		{
			string[] array = SystemInfo.operatingSystem.Split(' ');
			if (array.Length != 0)
			{
				_osName = array[0];
			}
		}
		return _osName;
	}

	public void SetOaid(string value)
	{
		_oaid = value;
	}

	public virtual string GetOaid()
	{
		return _oaid;
	}

	public virtual string GetAndroidId()
	{
		return _androidId;
	}

	public virtual string GetIdfa()
	{
		return _idfa;
	}

	public string GetDeviceModel()
	{
		if (_deviceModel.Length == 0)
		{
			_deviceModel = SystemInfo.deviceModel;
		}
		return _deviceModel;
	}

	public string GetPackageName()
	{
		if (_packageName.Length == 0)
		{
			_packageName = Application.identifier;
		}
		return _packageName;
	}

	public string GetAppVersion()
	{
		if (_appVersion.Length == 0)
		{
			_appVersion = Application.version;
		}
		return _appVersion;
	}

	public int GetTimeZone()
	{
		if (_timeZone == 0)
		{
			_timeZone = TimeZoneInfo.Local.BaseUtcOffset.Hours;
		}
		return _timeZone;
	}

	public string GetIP()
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
		return "127.0.0.1";
	}
}
