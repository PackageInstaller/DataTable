using System;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_RenderAccuracy : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		if (GameSettingManager.GetSettingValue(SettingType.SuperResolution, 0) == 1)
		{
			DeviceGradingManager.SetQualityValue("RenderScale", ((float)value / 100f).ToString());
		}
	}

	public override int GetDisplayValue()
	{
		if (GameSettingManager.GetSettingValue(SettingType.SuperResolution) != "1")
		{
			return (int)Math.Round(float.Parse(DeviceGradingManager.GetQualityValue("RenderScale")) * 100f);
		}
		return base.GetDisplayValue();
	}

	public override bool GetIsBlock()
	{
		return GameSettingManager.GetSettingValue(SettingType.SuperResolution) != "1";
	}
}
