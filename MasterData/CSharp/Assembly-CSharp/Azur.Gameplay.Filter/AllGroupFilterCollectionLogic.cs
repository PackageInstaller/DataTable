using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Filter;

public class AllGroupFilterCollectionLogic : BaseFilterCollectionLogic
{
	public override bool CollectTargets(List<EntityHandle> checkEntityHandles, HashSet<int> globalExcludedEntityIds, ref List<int> entityIds)
	{
		bool result = false;
		foreach (EntityHandle checkEntityHandle in checkEntityHandles)
		{
			Func<EntityHandle, bool> func = checkTargetFunc;
			if (func == null || func(checkEntityHandle))
			{
				int entityId = checkEntityHandle.entity.data.entityId;
				entityIds.Add(entityId);
				globalExcludedEntityIds.Add(entityId);
				result = true;
			}
		}
		BaseFilterCollectionLogic.ExcludeCollectedTargets(checkEntityHandles, entityIds);
		return result;
	}
}
