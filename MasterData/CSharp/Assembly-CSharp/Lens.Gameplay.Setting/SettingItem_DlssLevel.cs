using System.Collections.Generic;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_DlssLevel : SettingItemOptionInt
{
	public override void ApplyPC()
	{
		ESuperResolution settingValue = (ESuperResolution)GameSettingManager.GetSettingValue(SettingType.SuperResolution, 0);
		if (settingValue != ESuperResolution.Off)
		{
			if (value == 4 && settingValue == ESuperResolution.Dlss)
			{
				DeviceGradingManager.SetQualityValue("RenderScale", "1");
			}
			else
			{
				DeviceGradingManager.SetQualityValue("SuperResolution Mode", ((value == 4) ? 3 : value).ToString());
			}
		}
	}

	public override void SetValueByPage(int v)
	{
		if (v == 4 && !IsDlssSelected())
		{
			v = 3;
		}
		base.SetValueByPage(v);
		GameSettingManager.RefreshUI(SettingType.RenderAccuracy);
	}

	public override bool GetCanShow()
	{
		SettingItem_SuperResolution settingData = GameSettingManager.GetSettingData<SettingItem_SuperResolution>(SettingType.SuperResolution);
		if (settingData != null)
		{
			return settingData.GetValueOrTemp() != 1;
		}
		return false;
	}

	public override List<SettingUIOption> GetOptions()
	{
		List<SettingUIOption> options = base.GetOptions();
		if (!IsDlssSelected())
		{
			options.RemoveAll((SettingUIOption option) => option.index == 4);
		}
		return options;
	}

	public override int GetDefaultValue()
	{
		if (IsDlssSelected() && GameSettingManager.IsUnder2K())
		{
			return 4;
		}
		return base.GetDefaultValue();
	}

	public override void LoadSaveData(string uid)
	{
		base.LoadSaveData(uid);
		ESuperResolution settingValue = (ESuperResolution)GameSettingManager.GetSettingValue(SettingType.SuperResolution, 0);
		if (value == 4 && (settingValue == ESuperResolution.Fsr || settingValue == ESuperResolution.XeSS))
		{
			SetValue(3);
			SaveToLocal();
		}
	}

	private static bool IsDlssSelected()
	{
		SettingItem_SuperResolution settingData = GameSettingManager.GetSettingData<SettingItem_SuperResolution>(SettingType.SuperResolution);
		if (settingData != null)
		{
			return settingData.GetValueOrTemp() == 2;
		}
		return false;
	}
}
