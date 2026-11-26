namespace Lens.Gameplay.Setting;

public abstract class SettingItemFill : SettingItemBase
{
	public abstract float GetFillValue(out string leftStr, out string rightStr, out int colorLevel);
}
