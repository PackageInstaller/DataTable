using System.Collections.Generic;
using Azur.Core.MMap;
using Gameplay.Modules.BigWorld.Core.Enum;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckTargetStayTypeChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		EHeroPetStayType conditionParam = (EHeroPetStayType)condition.conditionParam2;
		if (triggerData.target.entity is HeroEntity heroEntity)
		{
			return heroEntity.IsStayType(conditionParam);
		}
		if (triggerData.target.entity is PetEntity petEntity)
		{
			return petEntity.IsStayType(conditionParam);
		}
		if (triggerData.target.entity is MountEntity mountEntity)
		{
			return mountEntity.IsStayType(conditionParam);
		}
		return false;
	}
}
