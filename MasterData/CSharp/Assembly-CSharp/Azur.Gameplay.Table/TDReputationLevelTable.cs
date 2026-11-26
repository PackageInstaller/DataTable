using System.Collections.Generic;
using System.Linq;

namespace Azur.Gameplay.Table;

public class TDReputationLevelTable : TDBaseTable<TDReputationLevelTable, TDReputationLevel, int>
{
	protected override string tableName => "reputation_level";

	protected override string fingerprint => "8454e025d9725f41aac0ef6eb7cc9bbe";

	protected override void ClearExtend()
	{
	}

	public static TDReputationLevel GetTplByForceLv(int forceId, int level)
	{
		foreach (KeyValuePair<int, TDReputationLevel> item in TDBaseTable<TDReputationLevelTable, TDReputationLevel, int>.GetInstance())
		{
			TDReputationLevel value = item.Value;
			if (value.reputationId == forceId && value.reputationlevel == level)
			{
				return value;
			}
		}
		return default;
	}

	public static List<int> GetTotalForceList()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDReputationLevel> item in TDBaseTable<TDReputationLevelTable, TDReputationLevel, int>.GetInstance())
		{
			TDReputationLevel value = item.Value;
			if (!dictionary.ContainsKey(value.reputationId))
			{
				dictionary.Add(value.reputationId, value.reputationId);
			}
		}
		List<int> list = dictionary.Values.ToList();
		list.Sort((int a, int b) => a.CompareTo(b));
		return list;
	}

	public static List<TDReputationLevel> GetAllTplByForce(int forceId)
	{
		List<TDReputationLevel> list = new List<TDReputationLevel>();
		foreach (KeyValuePair<int, TDReputationLevel> item in TDBaseTable<TDReputationLevelTable, TDReputationLevel, int>.GetInstance())
		{
			TDReputationLevel value = item.Value;
			if (value.reputationId == forceId)
			{
				list.Add(value);
			}
		}
		list.Sort((TDReputationLevel a, TDReputationLevel b) => a.id.CompareTo(b.id));
		return list;
	}

	protected override TDReputationLevel OnGenData(TDReputationLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "reputationId", 1 },
			{ "reputationlevel", 2 },
			{ "reputationNeed", 3 },
			{ "reputationRecipe", 4 },
			{ "reputationProducts", 5 }
		};
	}
}
