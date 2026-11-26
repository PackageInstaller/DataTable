using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsDoubleDropTable : TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>
{
	protected override string tableName => "game_events_double_drop";

	protected override string fingerprint => "6e03bdb89247ed11956cea2117b564b3";

	protected override void ClearExtend()
	{
	}

	private void TryInit()
	{
		EnsureDataParsed();
	}

	public static bool GetDoubleDropStateByMaterialEntrustInfo(int doubleDropGameEventId, Dictionary<int, List<int>> typeInfo)
	{
		TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetInstance().TryInit();
		TDGameEventsDoubleDrop data = TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetData(doubleDropGameEventId);
		if (data != null && typeInfo != null)
		{
			foreach (int item in data.materialTypeid)
			{
				if (typeInfo.ContainsKey(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool GetDoubleDropStateByMaterialType(int doubleDropGameEventId, int materialType)
	{
		TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetInstance().TryInit();
		TDGameEventsDoubleDrop data = TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetData(doubleDropGameEventId);
		if (data != null)
		{
			return data.materialTypeid.IndexOf(materialType) >= 0;
		}
		return false;
	}

	public static bool GetDoubleDropStateByMainStoryGroup(int gameEventId, int group)
	{
		TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetInstance().TryInit();
		TDGameEventsDoubleDrop data = TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetData(gameEventId);
		if (data != null)
		{
			return data.entrustTypeid.IndexOf(group) >= 0;
		}
		return false;
	}

	public static bool GetMainStoryDoubleDropState(int gameEventId)
	{
		TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetInstance().TryInit();
		TDGameEventsDoubleDrop data = TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetData(gameEventId);
		if (data != null)
		{
			return data.entrustTypeid.Count > 0;
		}
		return false;
	}

	public static bool GetDailyEntrustDoubleDropState(int gameEventId)
	{
		TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetInstance().TryInit();
		TDGameEventsDoubleDrop data = TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetData(gameEventId);
		if (data != null)
		{
			return data.materialTypeid.Count > 0;
		}
		return false;
	}

	protected override TDGameEventsDoubleDrop OnGenData(TDGameEventsDoubleDrop data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "entrustTypeid", 2 },
			{ "materialTypeid", 3 },
			{ "upTime", 4 },
			{ "param", 5 }
		};
	}
}
