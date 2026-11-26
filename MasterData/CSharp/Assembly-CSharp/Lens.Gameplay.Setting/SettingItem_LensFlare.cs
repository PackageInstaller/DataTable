using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_LensFlare : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		int num = -1;
		if (value == 1)
		{
			num = 0;
		}
		else if (value == 2)
		{
			num = 1;
		}
		if (num != -1)
		{
			DeviceGradingManager.SetQualityValue("LensFlare", num.ToString());
		}
	}
}
