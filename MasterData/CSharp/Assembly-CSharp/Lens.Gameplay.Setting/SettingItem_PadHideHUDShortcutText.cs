using Lens.Gameplay.UI;

namespace Lens.Gameplay.Setting;

public class SettingItem_PadHideHUDShortcutText : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		ShortcutGuidePcManager.SetPadHideHUDShortcutText(value);
	}
}
