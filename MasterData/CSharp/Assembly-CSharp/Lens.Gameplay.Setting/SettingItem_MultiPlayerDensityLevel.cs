using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_MultiPlayerDensityLevel : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		if (AzurWorld.MultiPlayerCityMgr != null && AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			int num = -1;
			if (value == 1)
			{
				num = 1;
			}
			else if (value == 2)
			{
				num = 2;
			}
			else if (value == 3)
			{
				num = 3;
			}
			if (num != -1)
			{
				DeviceGradingManager.SetQualityValue("AOI", num.ToString());
			}
		}
	}
}
