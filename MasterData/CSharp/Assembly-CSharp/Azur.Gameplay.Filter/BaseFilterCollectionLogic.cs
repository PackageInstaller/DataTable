using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Filter;

public abstract class BaseFilterCollectionLogic : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public Func<EntityHandle, bool> checkTargetFunc { protected get; set; }

	void IClass.OnReset()
	{
		checkTargetFunc = null;
	}

	public virtual bool CollectTargets(List<EntityHandle> checkEntityHandles, HashSet<int> globalExcludedEntityIds, ref List<int> entityIds)
	{
		return false;
	}

	public static void ExcludeCollectedTargets(List<EntityHandle> entityHandles, List<int> collectedEntityIds)
	{
		int count = entityHandles.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			if (!collectedEntityIds.Contains(entityHandles.get_Item(i).entity.data.entityId))
			{
				entityHandles.set_Item(num, entityHandles.get_Item(i));
				num++;
			}
		}
		entityHandles.RemoveRange(num, count - num);
	}
}
