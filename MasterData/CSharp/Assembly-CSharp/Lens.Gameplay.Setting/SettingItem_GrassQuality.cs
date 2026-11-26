using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_GrassQuality : SettingItemOptionInt, IDeviceLoadSettings
{
	public override void ApplyCommon()
	{
		string qualityString = GetQualityString(value);
		if (!string.IsNullOrEmpty(qualityString))
		{
			DeviceGradingManager.SetQualityValue("GrassQuality", qualityString);
		}
	}

	public string GetQualityString(int v)
	{
		string result = string.Empty;
		switch (v)
		{
		case 1:
			result = "1";
			break;
		case 2:
			result = "2";
			break;
		case 3:
			result = "3";
			break;
		}
		return result;
	}
}
