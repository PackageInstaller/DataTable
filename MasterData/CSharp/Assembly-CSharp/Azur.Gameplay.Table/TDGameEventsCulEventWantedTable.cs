using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulEventWantedTable : TDBaseTable<TDGameEventsCulEventWantedTable, TDGameEventsCulEventWanted, int>
{
	private static readonly Dictionary<int, List<TDGameEventsCulEventWanted>> s_cacheBySystemId = new Dictionary<int, List<TDGameEventsCulEventWanted>>();

	protected override string tableName => "game_events_cul_event_wanted";

	protected override string fingerprint => "a51edb66ca81ac996f58f22c85acae84";

	protected override void ClearExtend()
	{
		s_cacheBySystemId.Clear();
	}

	public static List<TDGameEventsCulEventWanted> GetListBySystemId(int systemId)
	{
		if (s_cacheBySystemId.TryGetValue(systemId, out var value))
		{
			return value;
		}
		List<TDGameEventsCulEventWanted> list = new List<TDGameEventsCulEventWanted>();
		foreach (KeyValuePair<int, TDGameEventsCulEventWanted> item in TDBaseTable<TDGameEventsCulEventWantedTable, TDGameEventsCulEventWanted, int>.GetInstance())
		{
			if (item.Value.systemid == systemId)
			{
				list.Add(item.Value);
			}
		}
		s_cacheBySystemId.set_Item(systemId, list);
		return list;
	}

	public static bool IsWantedEvent(int eventID)
	{
		foreach (KeyValuePair<int, TDGameEventsCulEventWanted> item in TDBaseTable<TDGameEventsCulEventWantedTable, TDGameEventsCulEventWanted, int>.GetInstance())
		{
			if (item.Value.eventid != null && item.Value.eventid.Contains(eventID))
			{
				return true;
			}
		}
		return false;
	}

	protected override TDGameEventsCulEventWanted OnGenData(TDGameEventsCulEventWanted data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "systemid", 1 },
			{ "wantedicon", 2 },
			{ "posid", 3 },
			{ "shopid", 4 },
			{ "eventid", 5 },
			{ "bounty", 6 },
			{ "difficulty", 7 }
		};
	}
}
