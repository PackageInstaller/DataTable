using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_RetileHlod : SettingItemOptionInt
{
	public override void ApplyCommon()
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
			DeviceGradingManager.SetQualityValue("RetileHLOD", num.ToString());
		}
	}

	public override bool GetCanShow()
	{
		return false;
	}
}
