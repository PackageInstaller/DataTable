using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckElementIdChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (!(triggerData is IElementTrigger_Element elementTrigger_Element))
		{
			return false;
		}
		return elementTrigger_Element.ElementConfigID == condition.conditionParam2;
	}
}
