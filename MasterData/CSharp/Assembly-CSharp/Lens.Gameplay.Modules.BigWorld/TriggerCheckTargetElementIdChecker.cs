using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class TriggerCheckTargetElementIdChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		AliveEntity targetEntity = ConditionCheckerBase.GetTargetEntity(triggerData);
		if (targetEntity == null)
		{
			return false;
		}
		List<BaseElement> existElements = targetEntity.data.elementProperty.existElements;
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
