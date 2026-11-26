using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_AOQuality : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		base.ApplyCommon();
		int num = value;
		if (num != -1)
		{
			DeviceGradingManager.SetQualityValue("AO", num.ToString());
		}
	}
}
