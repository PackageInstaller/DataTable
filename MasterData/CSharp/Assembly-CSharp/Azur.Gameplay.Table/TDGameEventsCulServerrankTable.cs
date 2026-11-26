using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulServerrankTable : TDBaseTable<TDGameEventsCulServerrankTable, TDGameEventsCulServerrank, int>
{
	private Dictionary<int, List<TDGameEventsCulServerrank>> _activityConfigs;

	protected override string tableName => "game_events_cul_serverrank";

	protected override string fingerprint => "4871f8838c6f6129c1b91bffc65cc70c";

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
		_activityConfigs = new Dictionary<int, List<TDGameEventsCulServerrank>>();
		foreach (KeyValuePair<int, TDGameEventsCulServerrank> item in TDBaseTable<TDGameEventsCulServerrankTable, TDGameEventsCulServerrank, int>.GetInstance())
		{
			TDGameEventsCulServerrank value = item.Value;
			if (!_activityConfigs.TryGetValue(value.gameeventid, out var value2))
			{
				value2 = new List<TDGameEventsCulServerrank>();
				_activityConfigs.Add(value.gameeventid, value2);
			}
			value2.Add(value);
		}
		foreach (List<TDGameEventsCulServerrank> value3 in _activityConfigs.Values)
		{
			value3.Sort((TDGameEventsCulServerrank left, TDGameEventsCulServerrank right) => left.needscore.CompareTo(right.needscore));
		}
	}

	public IReadOnlyList<TDGameEventsCulServerrank> GetConfigs(int activityId)
	{
		EnsureCache();
		_activityConfigs.TryGetValue(activityId, out var value);
		return value;
	}

	protected override TDGameEventsCulServerrank OnGenData(TDGameEventsCulServerrank data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "gameeventid", 1 },
			{ "needscore", 2 },
			{ "predictpercent", 3 },
			{ "isrank", 4 }
		};
	}
}
