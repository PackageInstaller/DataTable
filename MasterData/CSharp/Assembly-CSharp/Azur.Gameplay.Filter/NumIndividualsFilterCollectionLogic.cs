using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Filter;

public class NumIndividualsFilterCollectionLogic : BaseFilterCollectionLogic
{
	public int quantity { private get; set; }

	public override bool CollectTargets(List<EntityHandle> checkEntityHandles, HashSet<int> globalExcludedEntityIds, ref List<int> entityIds)
	{
		if (quantity > checkEntityHandles.Count)
		{
			return false;
		}
		if (quantity <= 0)
		{
			return true;
		}
		bool result = false;
		int num = 0;
		foreach (EntityHandle checkEntityHandle in checkEntityHandles)
		{
			Func<EntityHandle, bool> func = checkTargetFunc;
			if (func == null || func(checkEntityHandle))
			{
				int entityId = checkEntityHandle.entity.data.entityId;
				entityIds.Add(entityId);
				globalExcludedEntityIds.Add(entityId);
				num++;
				if (num >= quantity)
				{
					result = true;
					break;
				}
			}
		}
		BaseFilterCollectionLogic.ExcludeCollectedTargets(checkEntityHandles, entityIds);
		return result;
	}
}
