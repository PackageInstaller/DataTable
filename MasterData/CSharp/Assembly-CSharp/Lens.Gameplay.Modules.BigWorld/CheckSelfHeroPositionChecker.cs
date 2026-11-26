using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckSelfHeroPositionChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (triggerData.self == null)
		{
			return false;
		}
		if (triggerData.self.GetEntity<AliveEntity>() is HeroEntity heroEntity)
		{
			int position = heroEntity.data.heroConfig.position;
			if (condition.conditionParamList != null)
			{
				return condition.conditionParamList.Contains(position);
			}
			return false;
		}
		return false;
	}
}
