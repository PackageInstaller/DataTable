using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckElementTypeChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (triggerData.elementParams != null && triggerData.types.Contains(condition.conditionParam2))
		{
			return true;
		}
		return false;
	}
}
