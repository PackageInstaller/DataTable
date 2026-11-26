using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_HeroShadowQuality : SettingItemOptionInt, IDeviceLoadSettings
{
	public override void ApplyCommon()
	{
		string qualityString = GetQualityString(value);
		if (!string.IsNullOrEmpty(qualityString))
		{
			DeviceGradingManager.SetQualityValue("CharacterShadow", qualityString);
		}
	}

	public string GetQualityString(int value)
	{
		return value.ToString();
	}
}
