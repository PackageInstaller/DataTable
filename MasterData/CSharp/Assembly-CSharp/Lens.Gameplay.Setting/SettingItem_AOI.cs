using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_AOI : SettingItemOptionInt, IDeviceLoadSettings
{
	public override void ApplyCommon()
	{
		if (AzurWorld.MultiPlayerCityMgr == null || !AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			int num = value;
			if (num != -1)
			{
				DeviceGradingManager.SetQualityValue("AOI", num.ToString());
			}
		}
	}

	public string GetQualityString(int value)
	{
		return value.ToString();
	}
}
