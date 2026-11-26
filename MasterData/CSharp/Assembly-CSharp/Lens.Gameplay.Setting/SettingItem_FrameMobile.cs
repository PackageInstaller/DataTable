using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_FrameMobile : SettingItemOptionInt, IDeviceLoadSettings
{
	private Dictionary<int, Dictionary<int, int>> frameConfig = new Dictionary<int, Dictionary<int, int>>
	{
		{
			1,
			new Dictionary<int, int>
			{
				{ 1, 25 },
				{ 2, 30 },
				{ 3, 30 }
			}
		},
		{
			2,
			new Dictionary<int, int>
			{
				{ 1, 25 },
				{ 2, 30 },
				{ 3, 45 }
			}
		},
		{
			3,
			new Dictionary<int, int>
			{
				{ 1, 25 },
				{ 2, 30 },
				{ 3, 60 }
			}
		},
		{
			4,
			new Dictionary<int, int>
			{
				{ 1, 30 },
				{ 2, 45 },
				{ 3, 60 }
			}
		}
	};

	public override void ApplyMobile()
	{
		string qualityString = GetQualityString(value);
		if (!string.IsNullOrEmpty(qualityString))
		{
			DeviceGradingManager.SetQualityValue("TargetFrameRate", qualityString);
		}
	}

	public override void LoadSaveData(string uid)
	{
		base.LoadSaveData(uid);
		if (DeviceGradingManager.deviceGrade == DeviceGradingManager.EDeviceGrade.Low)
		{
			value = Math.Clamp(value, 1, 2);
		}
	}

	public override List<SettingUIOption> GetOptions()
	{
		List<SettingUIOption> options = base.GetOptions();
		if (DeviceGradingManager.deviceGrade == DeviceGradingManager.EDeviceGrade.Low)
		{
			options.RemoveLast();
		}
		return options;
	}

	public override int GetDefaultValue()
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			DeviceGradingManager.EDeviceGrade deviceGrade = DeviceGradingManager.deviceGrade;
			if (deviceGrade == DeviceGradingManager.EDeviceGrade.High || deviceGrade == DeviceGradingManager.EDeviceGrade.Ultra)
			{
				return 1;
			}
			return 2;
		}
		return base.GetDefaultValue();
	}

	public string GetQualityString(int value)
	{
		return value.ToString();
	}
}
