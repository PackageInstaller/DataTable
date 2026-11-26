using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Table;

public struct TDWorldEnemyGroupRandom
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetInstance().GetInt(rowOffset, 0);

	public string enemyGroupRandom => TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString enemyGroupRandomVStr => TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetInstance().GetVString(rowOffset, 1);

	public string commonCondition => TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString commonConditionVStr => TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetInstance().GetVString(rowOffset, 2);

	public string conditionCompleteEnemyGroup => TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString conditionCompleteEnemyGroupVStr => TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetInstance().GetVString(rowOffset, 3);

	public bool slotTemplateGuid => TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetInstance().GetBool(rowOffset, 4);

	public int slotNum => TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetInstance().GetInt(rowOffset, 5);

	public ConditionData CommonConditionList()
	{
		if (string.IsNullOrEmpty(commonCondition))
		{
			return null;
		}
		return ConditionDataParser.ParseListList(commonCondition);
	}

	public List<int> EnemyGroupList()
	{
		List<int> list = new List<int>();
		List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
		Dictionary<int, string> dict = AzurCollectionPool<Dictionary<int, string>, KeyValuePair<int, string>>.Get();
		list2.Clear();
		dict.Clear();
		enemyGroupRandom.ToDict(ref dict);
		foreach (string value in dict.Values)
		{
			list2.Clear();
			value.ToListInt(list2);
			for (int i = 0; i < list2.Count; i++)
			{
				if (i % 2 == 0)
				{
					list.Add(list2.get_Item(i));
				}
			}
		}
		dict.Clear();
		list2.Clear();
		AzurCollectionPool<List<int>, int>.Release(list2);
		AzurCollectionPool<Dictionary<int, string>, KeyValuePair<int, string>>.Release(dict);
		return list;
	}

	public static bool operator ==(TDWorldEnemyGroupRandom left, TDWorldEnemyGroupRandom right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldEnemyGroupRandom left, TDWorldEnemyGroupRandom right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldEnemyGroupRandom? left, TDWorldEnemyGroupRandom? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDWorldEnemyGroupRandom? left, TDWorldEnemyGroupRandom? right)
	{
		return !(left == right);
	}
}
