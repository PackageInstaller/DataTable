using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class TriggerSelfEntityIdChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		AliveEntity selfEntity = ConditionCheckerBase.GetSelfEntity(triggerData);
		if (selfEntity == null)
		{
			return false;
		}
		return selfEntity.data.entityId == condition.conditionParam2;
	}
}
