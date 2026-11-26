using System;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_HeroDamageTextOpacity : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		DamageTextManager.SetHeroDamageTextOpacity(Math.Clamp((float)value / 100f, 0f, 1f));
	}
}
