using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_VSync : SettingItemOptionInt
{
	public override void ApplyPC()
	{
		if (value == 2)
		{
			DeviceGradingManager.SetQualityValue("VSync", "1");
		}
		else
		{
			DeviceGradingManager.SetQualityValue("VSync", "0");
		}
	}

	public override void SetValueByPage(int v)
	{
		base.SetValueByPage(v);
		GameSettingManager.RefreshUI(SettingType.Frame);
	}
}
