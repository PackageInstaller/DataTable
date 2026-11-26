using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulFinalrecordTable : TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>
{
	private Dictionary<(int activityId, int rating), TDGameEventsCulFinalrecord> _activityRatingConfigs;

	private Dictionary<int, List<TDGameEventsCulFinalrecord>> _activityConfigs;

	protected override string tableName => "game_events_cul_finalrecord";

	protected override string fingerprint => "bc23fa66eac25ba46626bd1e16785c6e";

	protected override void ClearExtend()
	{
		_activityRatingConfigs = null;
		_activityConfigs = null;
	}

	private void EnsureCache()
	{
		if (_activityRatingConfigs != null)
		{
			return;
		}
		EnsureDataParsed();
		_activityRatingConfigs = new Dictionary<(int, int), TDGameEventsCulFinalrecord>(TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().count);
		_activityConfigs = new Dictionary<int, List<TDGameEventsCulFinalrecord>>();
		foreach (KeyValuePair<int, TDGameEventsCulFinalrecord> item in TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance())
		{
			TDGameEventsCulFinalrecord value = item.Value;
			_activityRatingConfigs.set_Item((value.activityid, value.rating), value);
			if (!_activityConfigs.TryGetValue(value.activityid, out var value2))
			{
				value2 = new List<TDGameEventsCulFinalrecord>();
				_activityConfigs.Add(value.activityid, value2);
			}
			value2.Add(value);
		}
	}

	public TDGameEventsCulFinalrecord GetData(int activityId, int rating)
	{
		EnsureCache();
		_activityRatingConfigs.TryGetValue((activityId, rating), out var value);
		return value;
	}

	public int GetRankByScore(int activityId, ulong score)
	{
		EnsureCache();
		if (!_activityConfigs.TryGetValue(activityId, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (TDGameEventsCulFinalrecord item in value)
		{
			if (score >= (ulong)item.needScore && item.rating > num)
			{
				num = item.rating;
			}
		}
		return num;
	}

	protected override TDGameEventsCulFinalrecord OnGenData(TDGameEventsCulFinalrecord data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "ID", 0 },
			{ "rating", 1 },
			{ "activityid", 2 },
			{ "needScore", 3 },
			{ "resource", 4 },
			{ "resource1", 5 }
		};
	}
}
