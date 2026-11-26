using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_Frame : SettingItemOptionInt
{
	public static bool has90Frame
	{
		get
		{
			DeviceGradingManager.EDeviceGrade deviceGrade = DeviceGradingManager.deviceGrade;
			return deviceGrade == DeviceGradingManager.EDeviceGrade.High || deviceGrade == DeviceGradingManager.EDeviceGrade.Ultra;
		}
	}

	public static bool has120Frame => DeviceGradingManager.deviceGrade == DeviceGradingManager.EDeviceGrade.Ultra;

	public override void ApplyPC()
	{
		int num = 0;
		if (value == 1)
		{
			num = 1;
		}
		else if (value == 2)
		{
			num = 2;
		}
		else if (value == 3)
		{
			num = 3;
		}
		else if (value == 4)
		{
			num = 4;
		}
		else if (value == 5)
		{
			num = 5;
		}
		if (num != 0)
		{
			DeviceGradingManager.SetQualityValue("TargetFrameRate", num.ToString());
		}
	}

	public override List<SettingUIOption> GetOptions()
	{
		List<SettingUIOption> options = base.GetOptions();
		if (AppConfigManager.Platform == EAppPlatform.Standalone)
		{
			if (!has120Frame)
			{
				options.RemoveAt(3);
			}
			if (!has90Frame)
			{
				options.RemoveAt(2);
			}
		}
		return options;
	}

	public override bool GetIsBlock()
	{
		SettingItem_VSync settingData = GameSettingManager.GetSettingData<SettingItem_VSync>(SettingType.VSync);
		if (settingData != null && settingData.GetValueOrTemp() == 2)
		{
			return true;
		}
		return base.GetIsBlock();
	}

	public override void LoadSaveData(string uid)
	{
		base.LoadSaveData(uid);
		if (value == 4 && !has120Frame)
		{
			value = 3;
		}
		if (value == 3 && !has90Frame)
		{
			value = 2;
		}
	}

	public void LoadFirstDefaultData()
	{
		string lastUid = GameSettingManager.lastUid;
		if (AppConfigManager.IsPcPlatform && !string.IsNullOrEmpty(lastUid))
		{
			if (!string.IsNullOrEmpty(PlayerPrefsUtility.GetString($"setting_{lastUid}_{(int)settingType}")))
			{
				Apply();
			}
			else
			{
				RefreshValueWithEngine();
			}
		}
	}

	public void RefreshValueWithEngine()
	{
		int num = AzurQualityIDs.Azur.Data.FrameRate.Value;
		int num2 = 0;
		switch (num)
		{
		case 30:
			num2 = 1;
			break;
		case 60:
			num2 = 2;
			break;
		case 90:
			num2 = 3;
			break;
		case 120:
			num2 = 4;
			break;
		case -1:
			num2 = 5;
			break;
		}
		if (num2 != 0)
		{
			SetValue(num2);
			hasTemp = false;
			tempValue = 0;
			SaveToLocal();
			RefreshUI();
		}
	}
}
