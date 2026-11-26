using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal class CheckFsmStateNotChecker : ConditionCheckerBase
{
	public override bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		if (triggerData.target == null)
		{
			return false;
		}
		AliveEntity entity = triggerData.target.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return false;
		}
		return !condition.conditionParamList.Contains((int)entity.state.currentFsmStateType);
	}
}
