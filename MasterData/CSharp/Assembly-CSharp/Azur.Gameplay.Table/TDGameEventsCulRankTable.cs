using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulRankTable : TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>
{
	private Dictionary<int, List<TDGameEventsCulRank>> _activityConfigs;

	protected override string tableName => "game_events_cul_rank";

	protected override string fingerprint => "6d6a0999222c8d6ac0d59544e08c7ac4";

	protected override void ClearExtend()
	{
		_activityConfigs = null;
	}

	private void EnsureCache()
	{
		if (_activityConfigs != null)
		{
			return;
		}
		EnsureDataParsed();
		_activityConfigs = new Dictionary<int, List<TDGameEventsCulRank>>();
		foreach (KeyValuePair<int, TDGameEventsCulRank> item in TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>.GetInstance())
		{
			TDGameEventsCulRank value = item.Value;
			if (!_activityConfigs.TryGetValue(value.systemid, out var value2))
			{
				value2 = new List<TDGameEventsCulRank>();
				_activityConfigs.Add(value.systemid, value2);
			}
			value2.Add(value);
		}
		foreach (List<TDGameEventsCulRank> value3 in _activityConfigs.Values)
		{
			value3.Sort((TDGameEventsCulRank left, TDGameEventsCulRank right) => left.needTotalAttr.CompareTo(right.needTotalAttr));
		}
	}

	public TDGameEventsCulRank GetDataByTotalAttr(int activityId, int totalAttr)
	{
		EnsureCache();
		if (!_activityConfigs.TryGetValue(activityId, out var value) || value.Count == 0)
		{
			return default;
		}
		TDGameEventsCulRank result = value.get_Item(0);
		foreach (TDGameEventsCulRank item in value)
		{
			if (totalAttr <= item.needTotalAttr)
			{
				break;
			}
			result = item;
		}
		return result;
	}

	protected override TDGameEventsCulRank OnGenData(TDGameEventsCulRank data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "ID", 0 },
			{ "systemid", 1 },
			{ "rank", 2 },
			{ "needTotalAttr", 3 },
			{ "coefficient", 4 }
		};
	}
}
