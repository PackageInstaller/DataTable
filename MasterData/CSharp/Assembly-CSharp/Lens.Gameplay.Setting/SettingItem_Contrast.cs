using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_Contrast : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		GlobalEffectManager.SetBSCContrast(0.04f * (float)value - 2f);
	}

	public override void SetValueByPage(int v)
	{
		base.SetValueByPage(v);
		GameSettingManager.GetSettingData(SettingType.ColorPreview)?.RefreshUI();
	}
}
