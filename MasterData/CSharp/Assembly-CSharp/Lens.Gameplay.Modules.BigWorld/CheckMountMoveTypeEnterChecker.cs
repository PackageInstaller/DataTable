using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckMountMoveTypeEnterChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (!(triggerData is IElementTrigger_Mount elementTrigger_Mount))
		{
			return false;
		}
		ControlProperty.EMoveType conditionParam = (ControlProperty.EMoveType)condition.conditionParam2;
		if (triggerData.self.entity is MountEntity { data: var data } && data.entityType == EEntityType.Mount && data.isMainControl)
		{
			return elementTrigger_Mount.CurrMountState == (int)conditionParam;
		}
		return false;
	}
}
