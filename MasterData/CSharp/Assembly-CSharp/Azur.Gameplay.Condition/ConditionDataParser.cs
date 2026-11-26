using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Condition;

public static class ConditionDataParser
{
	public static ConditionData ParseListList(string strCondition)
	{
		List<List<int>> retList = AzurCollectionPool<List<List<int>>, List<int>>.Get();
		strCondition.ToListList(ref retList);
		if (retList.Count == 0)
		{
			AzurCollectionPool<List<List<int>>, List<int>>.Release(retList);
			return null;
		}
		ConditionData conditionData = PoolManager.Instance.FastGet<ConditionData>();
		conditionData.InitLogicCondition(ELogicConditionType.And);
		for (int i = 0; i < retList.Count; i++)
		{
			List<int> list = retList.get_Item(i);
			ConditionData conditionData2 = PoolManager.Instance.FastGet<ConditionData>();
			conditionData2.InitWorldCondition((ECondType)list.get_Item(0));
			conditionData2.InitParams(list, skipFirst: false);
			conditionData.AddSubConditionData(conditionData2);
		}
		retList.Clear();
		AzurCollectionPool<List<List<int>>, List<int>>.Release(retList);
		return conditionData;
	}
}
