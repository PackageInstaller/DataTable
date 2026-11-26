using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_DamageTextSize : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		switch (value)
		{
		case 1:
			DamageTextManager.SetDamageTextEnable(enable: false);
			break;
		case 2:
			DamageTextManager.SetDamageTextScale(2);
			break;
		case 3:
			DamageTextManager.SetDamageTextScale(1);
			break;
		case 4:
			DamageTextManager.SetDamageTextScale(0);
			break;
		}
	}
}
