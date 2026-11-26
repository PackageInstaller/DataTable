using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckSkillSlotChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (!(triggerData is IElementTrigger_Skill elementTrigger_Skill))
		{
			return false;
		}
		return condition.conditionParam2 == elementTrigger_Skill.SkillSlot;
	}
}
