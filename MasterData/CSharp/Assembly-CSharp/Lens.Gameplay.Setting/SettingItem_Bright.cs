using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_Bright : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		float bSCBright = ((value > 50) ? (0.036f * (float)value - 0.8f) : (0.012f * (float)value + 0.4f));
		GlobalEffectManager.SetBSCBright(bSCBright);
	}

	public override void SetValueByPage(int v)
	{
		base.SetValueByPage(v);
		GameSettingManager.GetSettingData(SettingType.ColorPreview)?.RefreshUI();
	}
}
