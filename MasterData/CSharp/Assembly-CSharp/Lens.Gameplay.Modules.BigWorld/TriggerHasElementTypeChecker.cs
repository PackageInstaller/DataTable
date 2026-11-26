using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class TriggerHasElementTypeChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (triggerTargetList == null)
		{
			return false;
		}
		for (int i = 0; i < triggerTargetList.Count; i++)
		{
			AliveEntity entity = triggerTargetList.get_Item(i).GetEntity<AliveEntity>();
			if (entity != null && entity.data.aliveState != EEntityAliveState.Dead && ConditionCheckerBase.HasElementType(entity, condition.conditionParam2))
			{
				return true;
			}
		}
		return false;
	}
}
