using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class DeviceInfoRatingHelper
{
	private const float _0024vXA = 1800f;

	private const float _0024VXA = 2000f;

	private const float _0024wXA = 2300f;

	private const int _0024WXA = 4;

	private const int _0024xXA = 6;

	private const float _0024XXA = 2049f;

	private const float _0024yXA = 4097f;

	private const float _0024YXA = 5999f;

	private const float _0024zXA = 4095f;

	private const float _0024ZXA = 4097f;

	private const float _0024ayA = 5999f;

	public static DeviceRatingLevel _0024Rob()
	{
		Debug.Log($"SystemInfo graphicsDeviceName: {SystemInfo.graphicsDeviceName}; graphicsDeviceVendor {SystemInfo.graphicsDeviceVendor}; gMemory:{SystemInfo.graphicsMemorySize}; graphicsDeviceVersion:{SystemInfo.graphicsDeviceVersion}");
		if (Application.isEditor)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Perfect;
		}
		switch (Application.platform)
		{
		case RuntimePlatform.Android:
			return _0024Sob();
		case RuntimePlatform.OSXPlayer:
		case RuntimePlatform.IPhonePlayer:
			return _0024Uob();
		case RuntimePlatform.WindowsPlayer:
			return DeviceRatingLevel.DeviceRatingLevel_Perfect;
		default:
			return DeviceRatingLevel.DeviceRatingLevel_Medium;
		}
	}

	public static bool _0024sob()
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

	private static DeviceRatingLevel _0024Sob()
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
						return (DeviceRatingLevel)Math.Min((int)_0024tob(SystemInfo.systemMemorySize), (int)_0024Vob(item.Value.DeviceRatingLevel));
					}
					return item.Value.DeviceRatingLevel;
				}
			}
			Debug.LogError($"GetCurrSystemInfoRatingLevel4Android gpuDeviceName: {graphicsDeviceName} not matched");
			return _0024vob();
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("{0} : {1}", "DeviceInfoRatingHelper.GetCurrSystemInfoRatingLevel4Android", arg));
			return DeviceRatingLevel.DeviceRatingLevel_Medium;
		}
	}

	private static DeviceRatingLevel _0024tob(int p1)
	{
		if ((float)p1 < 2049f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Low;
		}
		if ((float)p1 > 2049f && (float)p1 < 4097f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Medium;
		}
		if ((float)p1 > 4097f && (float)p1 < 5999f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_High;
		}
		if ((float)p1 > 5999f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Perfect;
		}
		return DeviceRatingLevel.DeviceRatingLevel_Medium;
	}

	private static DeviceRatingLevel _0024Tob(int p1)
	{
		if (p1 < 4)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Low;
		}
		if (p1 >= 4 && p1 < 6)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Medium;
		}
		if (p1 == 6)
		{
			return DeviceRatingLevel.DeviceRatingLevel_High;
		}
		if (p1 > 6)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Perfect;
		}
		return DeviceRatingLevel.DeviceRatingLevel_Medium;
	}

	private static DeviceRatingLevel _0024uob(int p1)
	{
		if ((float)p1 < 1800f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Low;
		}
		if ((float)p1 > 1800f && (float)p1 < 2000f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Medium;
		}
		if ((float)p1 > 2000f && (float)p1 < 2300f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_High;
		}
		if ((float)p1 > 2300f)
		{
			return DeviceRatingLevel.DeviceRatingLevel_Perfect;
		}
		return DeviceRatingLevel.DeviceRatingLevel_Medium;
	}

	private static DeviceRatingLevel _0024Uob()
	{
		string value = SystemInfo.deviceModel.ToLower();
		foreach (KeyValuePair<int, ConfigDataIosDeviceSystemInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataIosDeviceSystemInfo())
		{
			if (item.Value.DeviceModel.ToLower().Contains(value))
			{
				return _0024Vob(item.Value.DeviceRatingLevel);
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

	private static DeviceRatingLevel _0024vob()
	{
		DeviceRatingLevel val = _0024tob(SystemInfo.systemMemorySize);
		DeviceRatingLevel val2 = _0024Tob(SystemInfo.processorCount);
		return (DeviceRatingLevel)Math.Min(val2: (int)_0024uob(SystemInfo.processorFrequency), val1: Math.Min((int)val, (int)val2));
	}

	private static DeviceRatingLevel _0024Vob(DeviceRatingLevel p1)
	{
		return p1 switch
		{
			DeviceRatingLevel.DeviceRatingLevel_High => DeviceRatingLevel.DeviceRatingLevel_High, 
			DeviceRatingLevel.DeviceRatingLevel_Medium => DeviceRatingLevel.DeviceRatingLevel_Medium, 
			DeviceRatingLevel.DeviceRatingLevel_Low => DeviceRatingLevel.DeviceRatingLevel_Low, 
			DeviceRatingLevel.DeviceRatingLevel_Perfect => DeviceRatingLevel.DeviceRatingLevel_Perfect, 
			_ => DeviceRatingLevel.DeviceRatingLevel_Medium, 
		};
	}
}
