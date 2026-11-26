using System;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_AllyDamageTextOpacity : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		DamageTextManager.SetAllyDamageTextOpacity(Math.Clamp((float)value / 100f, 0f, 1f));
	}
}
