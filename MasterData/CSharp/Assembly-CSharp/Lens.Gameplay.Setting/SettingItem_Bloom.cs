using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_Bloom : SettingItemOptionInt, IDeviceLoadSettings
{
	public override void ApplyCommon()
	{
		int num = value;
		if (num != -1)
		{
			DeviceGradingManager.SetQualityValue("Bloom", num.ToString());
		}
	}

	public string GetQualityString(int value)
	{
		return value.ToString();
	}
}
