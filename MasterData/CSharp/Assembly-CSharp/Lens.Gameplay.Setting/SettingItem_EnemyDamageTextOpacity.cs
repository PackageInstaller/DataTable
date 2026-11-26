using System;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_EnemyDamageTextOpacity : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		DamageTextManager.SetEnemyDamageTextOpacity(Math.Clamp((float)value / 100f, 0f, 1f));
	}
}
