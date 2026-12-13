using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class DeviceInfoRatingHelper
{
	private const float _0024IVA = 1800f;

	private const float _0024jVA = 2000f;

	private const float _0024JVA = 2300f;

	private const int _0024kVA = 4;

	private const int _0024KVA = 6;

	private const float _0024lVA = 2049f;

	private const float _0024LVA = 4097f;

	private const float _0024mVA = 5999f;

	private const float _0024MVA = 4095f;

	private const float _0024nVA = 4097f;

	private const float _0024NVA = 5999f;

	public static DeviceRatingLevel _0024iNb()
	{
		Debug.Log($"SystemInfo graphicsDeviceName: {SystemInfo.graphicsDeviceName}; graphicsDeviceVendor {SystemInfo.graphicsDeviceVendor}; gMemory:{SystemInfo.graphicsMemorySize}; graphicsDeviceVersion:{SystemInfo.graphicsDeviceVersion}");
		if (Application.isEditor)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Perfect;
		}
		switch (Application.platform)
		{
		case RuntimePlatform.Android:
			return _0024jNb();
		case RuntimePlatform.OSXPlayer:
		case RuntimePlatform.IPhonePlayer:
			return _0024lNb();
		case RuntimePlatform.WindowsPlayer:
			return DeviceRatingLevel.DeviceRatingLevel_Perfect;
		default:
			return DeviceRatingLevel.DeviceRatingLevel_Medium;
		}
	}

	public static bool _0024INb()
	{
		int systemMemorySize = SystemInfo.systemMemorySize;
		switch (Application.platform)
		{
		case RuntimePlatform.Android:
			return (float)systemMemorySize < 2049f;
		case RuntimePlatform.OSXPlayer:
		case RuntimePlatform.IPhonePlayer:
			return (float)systemMemorySize < 4095f;
		default:
			return false;
		}
	}

	private static DeviceRatingLevel _0024jNb()
	{
		try
		{
			string graphicsDeviceName = SystemInfo.graphicsDeviceName;
			foreach (KeyValuePair<int, ConfigDataDeviceSystemInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataDeviceSystemInfo())
			{
				if (Regex.IsMatch(graphicsDeviceName, item.Value.GpuNameMatchStr))
				{
					Debug.LogError($"GetCurrSystemInfoRatingLevel4Android gpuDeviceName: {graphicsDeviceName}  matched {item.Value.GpuNameMatchStr}, level {item.Value.DeviceRatingLevel}");
					if (item.Value.DeviceRatingLevel == DeviceRatingLevel.DeviceRatingLevel_Medium)
					{
						return (DeviceRatingLevel)Math.Min((int)_0024JNb(SystemInfo.systemMemorySize), (int)_0024mNb(item.Value.DeviceRatingLevel));
					}
					return item.Value.DeviceRatingLevel;
				}
			}
			Debug.LogError($"GetCurrSystemInfoRatingLevel4Android gpuDeviceName: {graphicsDeviceName} not matched");
			return _0024LNb();
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("{0} : {1}", "DeviceInfoRatingHelper.GetCurrSystemInfoRatingLevel4Android", arg));
			return DeviceRatingLevel.DeviceRatingLevel_Medium;
		}
	}

	private static DeviceRatingLevel _0024JNb(int _1)
	{
		if ((float)_1 < 2049f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Low;
		}
		if ((float)_1 > 2049f && (float)_1 < 4097f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Medium;
		}
		if ((float)_1 > 4097f && (float)_1 < 5999f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_High;
		}
		if ((float)_1 > 5999f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Perfect;
		}
		return DeviceRatingLevel.DeviceRatingLevel_Medium;
	}

	private static DeviceRatingLevel _0024kNb(int _1)
	{
		if (_1 < 4)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Low;
		}
		if (_1 >= 4 && _1 < 6)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Medium;
		}
		if (_1 == 6)
		{
			return DeviceRatingLevel.DeviceRatingLevel_High;
		}
		if (_1 > 6)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Perfect;
		}
		return DeviceRatingLevel.DeviceRatingLevel_Medium;
	}

	private static DeviceRatingLevel _0024KNb(int _1)
	{
		if ((float)_1 < 1800f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Low;
		}
		if ((float)_1 > 1800f && (float)_1 < 2000f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Medium;
		}
		if ((float)_1 > 2000f && (float)_1 < 2300f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_High;
		}
		if ((float)_1 > 2300f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Perfect;
		}
		return DeviceRatingLevel.DeviceRatingLevel_Medium;
	}

	private static DeviceRatingLevel _0024lNb()
	{
		string value = SystemInfo.deviceModel.ToLower();
		foreach (KeyValuePair<int, ConfigDataIosDeviceSystemInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataIosDeviceSystemInfo())
		{
			if (item.Value.DeviceModel.ToLower().Contains(value))
			{
				return _0024mNb(item.Value.DeviceRatingLevel);
			}
		}
		int systemMemorySize = SystemInfo.systemMemorySize;
		if ((float)systemMemorySize < 4095f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Low;
		}
		if ((float)systemMemorySize > 4097f && (float)systemMemorySize < 5999f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_High;
		}
		if ((float)systemMemorySize > 5999f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Perfect;
		}
		return DeviceRatingLevel.DeviceRatingLevel_High;
	}

	private static DeviceRatingLevel _0024LNb()
	{
		DeviceRatingLevel val = _0024JNb(SystemInfo.systemMemorySize);
		DeviceRatingLevel val2 = _0024kNb(SystemInfo.processorCount);
		return (DeviceRatingLevel)Math.Min(val2: (int)_0024KNb(SystemInfo.processorFrequency), val1: Math.Min((int)val, (int)val2));
	}

	private static DeviceRatingLevel _0024mNb(DeviceRatingLevel _1)
	{
		return _1 switch
		{
			DeviceRatingLevel.DeviceRatingLevel_High => DeviceRatingLevel.DeviceRatingLevel_High, 
			DeviceRatingLevel.DeviceRatingLevel_Medium => DeviceRatingLevel.DeviceRatingLevel_Medium, 
			DeviceRatingLevel.DeviceRatingLevel_Low => DeviceRatingLevel.DeviceRatingLevel_Low, 
			DeviceRatingLevel.DeviceRatingLevel_Perfect => DeviceRatingLevel.DeviceRatingLevel_Perfect, 
			_ => DeviceRatingLevel.DeviceRatingLevel_Medium, 
		};
	}
}
