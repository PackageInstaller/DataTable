using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_Module : SettingItemOptionInt, IDeviceLoadSettings
{
	public override void ApplyCommon()
	{
		int num = value;
		DeviceGradingManager.SetQualityValue("ModelQuality", num.ToString());
	}

	public string GetQualityString(int value)
	{
		return value.ToString();
	}
}
