using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckDamageTypeChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (!(triggerData is IElementTrigger_Damage elementTrigger_Damage))
		{
			return false;
		}
		bool num = condition.conditionParam2 == 9 || condition.conditionParam2 == (int)elementTrigger_Damage.DamageType;
		bool flag = condition.conditionParam3 == 10 || condition.conditionParam3 == (int)elementTrigger_Damage.DamageElementalType;
		return num & flag;
	}
}
