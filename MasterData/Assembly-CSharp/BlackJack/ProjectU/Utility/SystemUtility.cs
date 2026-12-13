using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class SystemUtility
{
	private static ConfigDataDeviceSetting s_deviceSetting = null;

	private static bool s_needUpdateDeviceSetting = true;

	public static ConfigDataDeviceSetting GetConfigDataDeviceSetting()
	{
		if (s_needUpdateDeviceSetting)
		{
			s_needUpdateDeviceSetting = false;
			IConfigDataLoader obj = GameManager.Instance.ConfigDataLoader as IConfigDataLoader;
			string text = SystemInfo.deviceModel.ToLower();
			foreach (KeyValuePair<int, ConfigDataDeviceSetting> item in obj.GetAllConfigDataDeviceSetting())
			{
				ConfigDataDeviceSetting value = item.Value;
				if (text.Contains(value.DeviceModel.ToLower()))
				{
					s_deviceSetting = value;
					break;
				}
			}
		}
		return s_deviceSetting;
	}

	public static void ClearConfigDataCacheForGM()
	{
		s_deviceSetting = null;
		s_needUpdateDeviceSetting = true;
	}

	public static bool IsiPhoneX()
	{
		string text = SystemInfo.deviceModel.ToLower();
		if (!text.Contains("iphone10,3"))
		{
			return text.Contains("iphone10,6");
		}
		return true;
	}

	public static bool IsLargeSystemMemory()
	{
		return SystemInfo.systemMemorySize > 4000;
	}

	public static BatteryStatus GetBatteryStatus()
	{
		return SystemInfo.batteryStatus;
	}

	public static float GetBatteryLevel()
	{
		return SystemInfo.batteryLevel;
	}
}
