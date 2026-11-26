using System;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_AllySkillOpacity : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		float num = value;
		num = Math.Clamp(num / 100f, 0f, 1f);
		EffectManager.globalConfig.SetAllyEffectOpacity(num);
	}

	public override int GetDefaultValue()
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			return Math.Clamp(TDGameTable.GetData("TEAMMATE_DEFAULT_EFFECT_MOBILE").intVal, 0, 100);
		}
		return Math.Clamp(TDGameTable.GetData("TEAMMATE_DEFAULT_EFFECT_PC").intVal, 0, 100);
	}
}
