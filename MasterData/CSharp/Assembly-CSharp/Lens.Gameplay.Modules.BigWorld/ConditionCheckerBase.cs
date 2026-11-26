using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class ConditionCheckerBase : IConditionChecker
{
	public abstract bool Check(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList);

	protected static AliveEntity GetTargetEntity(ElementTriggerDataBase triggerData)
	{
		return triggerData.target?.GetEntity<AliveEntity>();
	}

	protected static AliveEntity GetSelfEntity(ElementTriggerDataBase triggerData)
	{
		return triggerData.self?.GetEntity<AliveEntity>();
	}

	protected static bool IsEntityAlive(AliveEntity entity)
	{
		if (entity != null)
		{
			return entity.data.aliveState != EEntityAliveState.Dead;
		}
		return false;
	}

	protected static bool HasElementId(AliveEntity targetEntity, int elementId)
	{
		if (targetEntity == null)
		{
			return false;
		}
		if (targetEntity.data.aliveState == EEntityAliveState.Dead)
		{
			return false;
		}
		List<BaseElement> existElements = targetEntity.data.elementProperty.existElements;
		for (int i = 0; i < existElements.Count; i++)
		{
			BaseElement baseElement = existElements.get_Item(i);
			if (!baseElement.free && !(baseElement.config == null) && baseElement.elementConfigId == elementId)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasElementType(AliveEntity targetEntity, int elementType)
	{
		if (targetEntity == null)
		{
			return false;
		}
		if (targetEntity.data.aliveState == EEntityAliveState.Dead)
		{
			return false;
		}
		List<BaseElement> existElements = targetEntity.data.elementProperty.existElements;
		for (int i = 0; i < existElements.Count; i++)
		{
			BaseElement baseElement = existElements.get_Item(i);
			if (!baseElement.free && !(baseElement.config == null) && baseElement.types.Contains(elementType))
			{
				return true;
			}
		}
		return false;
	}
}
