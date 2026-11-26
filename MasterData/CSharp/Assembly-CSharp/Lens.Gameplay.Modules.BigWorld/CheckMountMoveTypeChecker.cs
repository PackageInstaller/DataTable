using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckMountMoveTypeChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		ControlProperty.EMoveType conditionParam = (ControlProperty.EMoveType)condition.conditionParam2;
		if (triggerData.self.entity is MountEntity { data: var data } && data.entityType == EEntityType.Mount && data.isMainControl)
		{
			return data.controlProperty.currentMoveType == conditionParam;
		}
		return false;
	}
}
