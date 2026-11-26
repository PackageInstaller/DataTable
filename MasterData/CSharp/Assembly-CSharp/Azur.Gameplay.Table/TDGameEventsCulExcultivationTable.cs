using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulExcultivationTable : TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>
{
	private Dictionary<(int, int, int), TDGameEventsCulExcultivation> cache;

	protected override string tableName => "game_events_cul_excultivation";

	protected override string fingerprint => "c5c378f1a78659384dd1704729f5576e";

	public TDGameEventsCulExcultivation GetData(int activityID, int type, int level)
	{
		if (cache == null)
		{
			EnsureDataParsed();
			cache = new Dictionary<(int, int, int), TDGameEventsCulExcultivation>(TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().count);
			foreach (KeyValuePair<int, TDGameEventsCulExcultivation> item in TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance())
			{
				TDGameEventsCulExcultivation value = item.Value;
				cache.set_Item((value.eventsid, value.type, value.lvl), value);
			}
		}
		if (cache.TryGetValue((activityID, type, level), out var value2))
		{
			return value2;
		}
		return default;
	}

	protected override TDGameEventsCulExcultivation OnGenData(TDGameEventsCulExcultivation data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "eventsid", 1 },
			{ "type", 2 },
			{ "lvl", 3 },
			{ "unlockcondition", 4 },
			{ "UXtype", 5 },
			{ "desc", 6 },
			{ "showcharid", 7 },
			{ "icon", 8 },
			{ "cost", 9 },
			{ "effect", 10 },
			{ "unlockdesc", 11 },
			{ "name", 12 },
			{ "unlockasst", 13 }
		};
	}
}
