using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_Shadow : SettingItemOptionInt, IDeviceLoadSettings
{
	public override void ApplyCommon()
	{
		string text = value.ToString();
		DeviceGradingManager.SetQualityValue("ShadowQuality", text);
	}

	public string GetQualityString(int value)
	{
		return value.ToString();
	}
}
