using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckSkillTypeChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (!(triggerData is IElementTrigger_Skill elementTrigger_Skill))
		{
			return false;
		}
		TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(elementTrigger_Skill.SkillId);
		if (data == null)
		{
			return false;
		}
		if (condition.conditionParam2 == 0)
		{
			return true;
		}
		List<int> skillTag = data.GetSkillTag();
		for (int i = 0; i < skillTag.Count; i++)
		{
			if (skillTag.get_Item(i) == condition.conditionParam2)
			{
				return true;
			}
		}
		return false;
	}
}
