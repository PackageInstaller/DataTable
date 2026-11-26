using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

internal class TriggerCheckSelfMonsterTypeChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (triggerData.self == null)
		{
			return false;
		}
		TDEnemy tDEnemy = default;
		AliveEntity entity = triggerData.self.GetEntity<AliveEntity>();
		if (entity is MonsterEntity monsterEntity)
		{
			tDEnemy = monsterEntity.data.config;
		}
		if (entity is KiBoBossEntity kiBoBossEntity)
		{
			tDEnemy = kiBoBossEntity.data.config;
		}
		if (tDEnemy != default(TDEnemy))
		{
			int conditionParam = condition.conditionParam2;
			int num = 1 << tDEnemy.enemyType;
			return (conditionParam & num) != 0;
		}
		return false;
	}
}
