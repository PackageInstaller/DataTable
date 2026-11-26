using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class TriggerSelfEntityTypeChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		AliveEntity selfEntity = ConditionCheckerBase.GetSelfEntity(triggerData);
		if (selfEntity == null)
		{
			return false;
		}
		return selfEntity.data.entityType == (EEntityType)condition.conditionParam2;
	}
}
