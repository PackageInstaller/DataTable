using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckTargetElementalTypeChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (triggerData.target == null)
		{
			return false;
		}
		AliveEntity entity = triggerData.target.GetEntity<AliveEntity>();
		if (entity != null)
		{
			int conditionParam = condition.conditionParam2;
			return (entity.data.elementProperty.entityElementType & conditionParam) != 0;
		}
		return false;
	}
}
