using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class DynParamProcessTriggerRect : DynParamProcessBase
{
	public override EntityDynamicParamType paramType => EntityDynamicParamType.TriggerRect;

	public DynParamProcessTriggerRect(LevelPlayRegionController regionCtrl)
		: base(regionCtrl)
	{
	}

	public override void OnListParamEffectiveChanged(EntityDynamicParamType paramType, IReadOnlyList<BaseEntityDynamicParam> paramValueList, IReadOnlyList<LevelPlayBaseEntity> entityList)
	{
		bool active = false;
		for (int i = 0; i < paramValueList.Count; i++)
		{
			if ((paramValueList.get_Item(i) as EntityParamTriggerRect).isPhysicNavTrigger)
			{
				active = true;
				break;
			}
		}
		LevelPlayUtil.GetMainCharacter()?.GetMoveComponent()?.SwtichPhysicalMovement(active);
	}
}
