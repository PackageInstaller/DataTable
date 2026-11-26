using System.Collections.Generic;
using Azur.Core.MMap;
using Gameplay.Modules.BigWorld.Core.Enum;

namespace Lens.Gameplay.Modules.BigWorld;

internal class TriggerCheckSelfStayTypeChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		EHeroPetStayType conditionParam = (EHeroPetStayType)condition.conditionParam2;
		if (triggerData.self.entity is HeroEntity heroEntity)
		{
			return heroEntity.IsStayType(conditionParam);
		}
		if (triggerData.self.entity is PetEntity petEntity)
		{
			return petEntity.IsStayType(conditionParam);
		}
		if (triggerData.self.entity is MountEntity mountEntity)
		{
			return mountEntity.IsStayType(conditionParam);
		}
		return false;
	}
}
