using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class TargetEntityIdChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		AliveEntity targetEntity = ConditionCheckerBase.GetTargetEntity(triggerData);
		if (targetEntity == null)
		{
			return false;
		}
		return targetEntity.data.entityId == condition.conditionParam2;
	}
}
