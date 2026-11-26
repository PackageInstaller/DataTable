using System;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_EnemySkillOpacity : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		float num = value;
		num = Math.Clamp(num / 100f, 0f, 1f);
		EffectManager.globalConfig.SetEnemyEffectOpacity(num);
	}
}
