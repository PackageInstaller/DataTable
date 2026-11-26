using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public static class ConditionHelper
{
	private static List<int> tempConditionIds = new List<int>();

	public static List<int> GetConditionParams(int conditionId, IReadOnlyList<IReadOnlyList<int>> conditionParamList, List<int> tempParamList)
	{
		if (conditionParamList == null || conditionParamList.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < conditionParamList.Count; i++)
		{
			IReadOnlyList<int> readOnlyList = conditionParamList.get_Item(i);
			if (readOnlyList != null && readOnlyList.Count != 0 && readOnlyList.get_Item(0) == conditionId)
			{
				tempParamList.Clear();
				tempParamList.AddRange(readOnlyList);
				return tempParamList;
			}
		}
		return null;
	}

	public static List<int> GetConditionIds(IReadOnlyList<IReadOnlyList<int>> conditionParamList)
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		if (conditionParamList != null && conditionParamList.Count > 0)
		{
			for (int i = 0; i < conditionParamList.Count; i++)
			{
				list.Add(conditionParamList.get_Item(i).get_Item(0));
			}
		}
		return list;
	}

	public static void ReleaseConditionIds(List<int> list)
	{
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	public static bool CheckConditions(IReadOnlyList<IReadOnlyList<int>> conditionParamList)
	{
		if (conditionParamList == null || conditionParamList.Count == 0)
		{
			return true;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		for (int i = 0; i < conditionParamList.Count; i++)
		{
			list.AddRange(conditionParamList.get_Item(i));
			if (!AzurWorld.ConditionMgr.SafeQuickCheck(list))
			{
				AzurCollectionPool<List<int>, int>.Release(list);
				return false;
			}
			list.Clear();
		}
		AzurCollectionPool<List<int>, int>.Release(list);
		return true;
	}

	public static bool CheckAllConditions(IReadOnlyList<IReadOnlyList<int>> conditionParamList, out List<int> failedIds, bool defaultValue = true)
	{
		tempConditionIds.Clear();
		failedIds = tempConditionIds;
		if (conditionParamList == null || conditionParamList.Count == 0)
		{
			return defaultValue;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		for (int i = 0; i < conditionParamList.Count; i++)
		{
			list.Clear();
			list.AddRange(conditionParamList.get_Item(i));
			if (!AzurWorld.ConditionMgr.SafeQuickCheck(list))
			{
				failedIds.Add(conditionParamList.get_Item(i).get_Item(0));
			}
		}
		AzurCollectionPool<List<int>, int>.Release(list);
		return failedIds.Count == 0;
	}
}
