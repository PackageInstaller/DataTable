using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_DepthOfField : SettingItemOptionInt, IDeviceLoadSettings
{
	public override void ApplyCommon()
	{
		string qualityString = GetQualityString(value);
		if (!string.IsNullOrEmpty(qualityString))
		{
			DeviceGradingManager.SetQualityValue("DepthOfField", qualityString.ToString());
		}
	}

	public string GetQualityString(int value)
	{
		string result = string.Empty;
		switch (value)
		{
		case 1:
			result = "0";
			break;
		case 2:
			result = "1";
			break;
		}
		return result;
	}
}
