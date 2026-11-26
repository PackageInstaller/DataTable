using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_ShadowType : SettingItemOptionInt
{
	public override void ApplyMobile()
	{
		int num = -1;
		if (value == 1)
		{
			num = 3;
		}
		else if (value == 2)
		{
			num = 2;
		}
		if (num != -1)
		{
			DeviceGradingManager.SetQualityValue("ShadowType", num.ToString());
		}
	}
}
