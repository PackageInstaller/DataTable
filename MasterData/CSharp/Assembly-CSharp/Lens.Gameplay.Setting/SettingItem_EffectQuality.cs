using Lens.Framework.Managers;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_EffectQuality : SettingItemOptionInt, IDeviceLoadSettings
{
	public override void ApplyCommon()
	{
		string qualityString = GetQualityString(value);
		if (!string.IsNullOrEmpty(qualityString))
		{
			DeviceQualityValueHandler.SetAgentLevel(AzurQualityIDs.EffectQuality, value);
			DeviceQualityValueHandler.SetAgentLevel(AzurQualityIDs.BattleUI, value);
			DeviceLoadCalculator.UpdateLevel("EffectQuality", qualityString);
		}
	}

	public string GetQualityString(int value)
	{
		return value.ToString();
	}
}
