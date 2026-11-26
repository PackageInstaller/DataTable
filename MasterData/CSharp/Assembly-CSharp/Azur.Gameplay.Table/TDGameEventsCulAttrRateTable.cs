using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulAttrRateTable : TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>
{
	private Dictionary<(int activityId, int rating), TDGameEventsCulAttrRate> _activityRatingConfigs;

	private Dictionary<int, List<TDGameEventsCulAttrRate>> _activityConfigs;

	protected override string tableName => "game_events_cul_attrRate";

	protected override string fingerprint => "6c30475d8ef70a40add72ed03b1f6c22";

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
		_activityRatingConfigs = new Dictionary<(int, int), TDGameEventsCulAttrRate>(TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().count);
		_activityConfigs = new Dictionary<int, List<TDGameEventsCulAttrRate>>();
		foreach (KeyValuePair<int, TDGameEventsCulAttrRate> item in TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance())
		{
			TDGameEventsCulAttrRate value = item.Value;
			_activityRatingConfigs.set_Item((value.eventid, value.rating), value);
			if (!_activityConfigs.TryGetValue(value.eventid, out var value2))
			{
				value2 = new List<TDGameEventsCulAttrRate>();
				_activityConfigs.Add(value.eventid, value2);
			}
			value2.Add(value);
		}
		foreach (List<TDGameEventsCulAttrRate> value3 in _activityConfigs.Values)
		{
			value3.Sort((TDGameEventsCulAttrRate left, TDGameEventsCulAttrRate right) => left.needAttr.CompareTo(right.needAttr));
		}
	}

	public TDGameEventsCulAttrRate GetData(int activityId, int rating)
	{
		EnsureCache();
		_activityRatingConfigs.TryGetValue((activityId, rating), out var value);
		return value;
	}

	public TDGameEventsCulAttrRate GetDataByValue(int activityId, int attributeValue)
	{
		EnsureCache();
		if (!_activityConfigs.TryGetValue(activityId, out var value) || value.Count == 0)
		{
			return default;
		}
		TDGameEventsCulAttrRate result = value.get_Item(0);
		foreach (TDGameEventsCulAttrRate item in value)
		{
			if (item.needAttr > attributeValue)
			{
				break;
			}
			result = item;
		}
		return result;
	}

	public TDGameEventsCulAttrRate GetNextData(int activityId, int rating)
	{
		EnsureCache();
		if (!_activityConfigs.TryGetValue(activityId, out var value))
		{
			return default;
		}
		for (int i = 0; i < value.Count - 1; i++)
		{
			if (value.get_Item(i).rating == rating)
			{
				return value.get_Item(i + 1);
			}
		}
		return default;
	}

	protected override TDGameEventsCulAttrRate OnGenData(TDGameEventsCulAttrRate data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "ID", 0 },
			{ "rating", 1 },
			{ "eventid", 2 },
			{ "needAttr", 3 },
			{ "ratingText", 4 },
			{ "ACBonus", 5 },
			{ "ACJian", 6 },
			{ "finalscore", 7 }
		};
	}
}
