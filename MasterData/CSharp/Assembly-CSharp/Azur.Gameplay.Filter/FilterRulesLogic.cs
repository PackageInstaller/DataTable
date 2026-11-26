using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Filter;

public class FilterRulesLogic : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public List<FilterLogic> filterLogicList { get; set; } = new List<FilterLogic>();

	public int numFilters => filterLogicList.Count;

	void IClass.OnReset()
	{
		foreach (FilterLogic filterLogic in filterLogicList)
		{
			ClassManager.Free(filterLogic);
		}
		filterLogicList.Clear();
	}

	public bool ExecuteFilters(List<int> limitedUsedIndices = null)
	{
		List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
		HashSet<int> hashSet = AzurCollectionPool<HashSet<int>, int>.Get();
		if (limitedUsedIndices == null)
		{
			foreach (FilterLogic filterLogic in filterLogicList)
			{
				if (!filterLogic.ExecuteFilter(allAliveEntity, hashSet))
				{
					AzurCollectionPool<HashSet<int>, int>.Release(hashSet);
					return false;
				}
			}
		}
		else
		{
			foreach (int limitedUsedIndex in limitedUsedIndices)
			{
				if (!filterLogicList.get_Item(limitedUsedIndex).ExecuteFilter(allAliveEntity, hashSet))
				{
					AzurCollectionPool<HashSet<int>, int>.Release(hashSet);
					return false;
				}
			}
		}
		AzurCollectionPool<HashSet<int>, int>.Release(hashSet);
		return true;
	}

	public bool QueryTargets(int batchIndex, ref List<int> entityIds)
	{
		if (entityIds == null)
		{
			entityIds = new List<int>();
		}
		entityIds.Clear();
		if (batchIndex >= filterLogicList.Count)
		{
			return false;
		}
		filterLogicList.get_Item(batchIndex).QueryTargets(ref entityIds);
		return true;
	}
}
