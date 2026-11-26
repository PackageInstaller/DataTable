using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_Saturation : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		float bSCSaturation = ((value > 50) ? (0.08f * (float)value - 4f) : (0.12f * (float)value - 6f));
		GlobalEffectManager.SetBSCSaturation(bSCSaturation);
	}

	public override void SetValueByPage(int v)
	{
		base.SetValueByPage(v);
		GameSettingManager.GetSettingData(SettingType.ColorPreview)?.RefreshUI();
	}
}
