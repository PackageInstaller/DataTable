using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_AntiAliasing : SettingItemOptionInt, IDeviceLoadSettings
{
	public override void ApplyPC()
	{
		int num = -1;
		if (value == 1)
		{
			num = 0;
		}
		else if (value == 2)
		{
			num = 2;
		}
		if (num != -1)
		{
			DeviceGradingManager.SetQualityValue("Antialiasing", num.ToString());
		}
	}

	public override void ApplyMobile()
	{
		int num = -1;
		if (value == 1)
		{
			num = 0;
		}
		else if (value == 2)
		{
			num = 1;
		}
		else if (value == 3)
		{
			num = 2;
		}
		if (num != -1)
		{
			DeviceGradingManager.SetQualityValue("Antialiasing", num.ToString());
		}
	}

	public string GetQualityString(int value)
	{
		string result = string.Empty;
		if (AppConfigManager.IsPcPlatform)
		{
			switch (value)
			{
			case 1:
				result = "0";
				break;
			case 2:
				result = "2";
				break;
			}
		}
		else
		{
			switch (value)
			{
			case 1:
				result = "0";
				break;
			case 2:
				result = "1";
				break;
			case 3:
				result = "2";
				break;
			}
		}
		return result;
	}

	public override int GetDefaultValue()
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			return 2;
		}
		return base.GetDefaultValue();
	}

	public void RefreshValueWithEngine()
	{
		AzurAntiAliasingMethod azurAntiAliasingMethod = AzurQualityIDs.Azur.Data.AntiAliasing.Value;
		int num = 0;
		switch (azurAntiAliasingMethod)
		{
		case AzurAntiAliasingMethod.TAA:
		case AzurAntiAliasingMethod.TAASMAA:
			num = ((!AppConfigManager.IsPcPlatform) ? 3 : 2);
			break;
		case AzurAntiAliasingMethod.SMAA:
			num = ((!AppConfigManager.IsPcPlatform) ? 2 : 0);
			break;
		default:
			num = 1;
			break;
		}
		if (num != 0)
		{
			SetValue(num);
			SaveToLocal();
			RefreshUI();
		}
	}

	public void LoadFirstDefaultData()
	{
		string lastUid = GameSettingManager.lastUid;
		if (!string.IsNullOrEmpty(lastUid))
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

	public override List<SettingUIOption> GetOptions()
	{
		List<SettingUIOption> options = base.GetOptions();
		for (int num = options.Count - 1; num >= 0; num--)
		{
			if (string.IsNullOrEmpty(options.get_Item(num).name))
			{
				options.RemoveAt(num);
			}
		}
		return options;
	}
}
