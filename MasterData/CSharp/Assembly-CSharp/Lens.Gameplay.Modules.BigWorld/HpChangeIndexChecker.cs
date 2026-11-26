using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class HpChangeIndexChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (triggerData.target == null)
		{
			return false;
		}
		if (triggerData.target.GetEntity<AliveEntity>() is MonsterEntity monsterEntity)
		{
			return monsterEntity.data.aliveProperty.hpIndex - 1 == condition.conditionParam2;
		}
		return false;
	}
}
