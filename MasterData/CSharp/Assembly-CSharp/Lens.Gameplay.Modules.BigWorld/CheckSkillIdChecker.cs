using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckSkillIdChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (!(triggerData is IElementTrigger_Skill elementTrigger_Skill))
		{
			return false;
		}
		return elementTrigger_Skill.SkillId == condition.conditionParam2;
	}
}
