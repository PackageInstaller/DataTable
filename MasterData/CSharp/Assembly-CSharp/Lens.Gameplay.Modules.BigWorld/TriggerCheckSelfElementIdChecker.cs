using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class TriggerCheckSelfElementIdChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		AliveEntity selfEntity = ConditionCheckerBase.GetSelfEntity(triggerData);
		if (selfEntity == null)
		{
			return false;
		}
		List<BaseElement> existElements = selfEntity.data.elementProperty.existElements;
		for (int i = 0; i < existElements.Count; i++)
		{
			if (existElements.get_Item(i).elementId == condition.conditionParam2)
			{
				return true;
			}
		}
		return false;
	}
}
