using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("受伤累计")]
public class TAccumulatedHitElementParams : TElementParams
{
	public enum EHitEClearType
	{
		[Description("切换英雄时清除元素")]
		SwitchHeroClearElement,
		[Description("切换英雄时清除累计伤害")]
		SwitchHeroClearHitDamage,
		[Description("脱战时清除元素")]
		ExitBattleClearElement,
		[Description("脱战时清除累计伤害")]
		ExitBattleClearHitDamage
	}

	[Label("自动引爆时需要触发的子元素")]
	public List<TElementParams> autoInjectElementDataList = new List<TElementParams>();

	public int time;

	public List<EHitEClearType> clearTypes = new List<EHitEClearType>();

	public override EElementType EElementType => EElementType.AccumulatedHit;

	public override Type RuntimeType => typeof(AccumulatedHitElement);
}
