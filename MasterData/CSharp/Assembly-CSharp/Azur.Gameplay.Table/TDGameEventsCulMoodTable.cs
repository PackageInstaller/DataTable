using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulMoodTable : TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>
{
	private Dictionary<(int, int), TDGameEventsCulMood> _cache;

	protected override string tableName => "game_events_cul_mood";

	protected override string fingerprint => "10e8f7fe4b14ee121cae0c978c7d2dd5";

	public TDGameEventsCulMood GetData(int activityID, int moodLevel)
	{
		EnsureDataParsed();
		if (_cache == null)
		{
			TDGameEventsCulMoodTable instance = TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance();
			_cache = new Dictionary<(int, int), TDGameEventsCulMood>(instance.count);
			foreach (KeyValuePair<int, TDGameEventsCulMood> item in instance)
			{
				_cache.set_Item((item.Value.systemId, item.Value.moodLevel), item.Value);
			}
		}
		if (_cache.TryGetValue((activityID, moodLevel), out var value))
		{
			return value;
		}
		return default;
	}

	protected override TDGameEventsCulMood OnGenData(TDGameEventsCulMood data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "moodLevel", 1 },
			{ "systemId", 2 },
			{ "moodName", 3 },
			{ "moodDesc", 4 },
			{ "moodModifier", 5 },
			{ "iconBg", 6 },
			{ "iconEmoji", 7 },
			{ "iconArrow", 8 }
		};
	}
}
