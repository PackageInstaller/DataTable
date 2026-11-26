using System.Collections.Generic;
using Unity.Mathematics;

namespace Azur.Gameplay.Table;

public class TDDungeonEntrustAreaTable : TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>
{
	private static int s_defaultConfigId;

	private static Dictionary<int, int> s_worldCityIdToId;

	protected override string tableName => "dungeon_entrust_area";

	protected override string fingerprint => "7a4c27bea79c1d6de4aee6304ef08a14";

	public static TDDungeonEntrustArea GetDataByWorldCityId(int worldCityId)
	{
		_TryInit();
		return TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetData(s_worldCityIdToId.GetValueOrDefault(worldCityId, s_defaultConfigId));
	}

	private static void _TryInit()
	{
		if (s_worldCityIdToId != null)
		{
			return;
		}
		s_worldCityIdToId = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDDungeonEntrustArea> item in TDBaseTable<TDDungeonEntrustAreaTable, TDDungeonEntrustArea, int>.GetInstance())
		{
			for (int i = 0; i < item.Value.areascope.Count; i++)
			{
				s_worldCityIdToId.set_Item(item.Value.areascope.get_Item(i), item.Key);
			}
			s_defaultConfigId = math.max(s_defaultConfigId, item.Key);
		}
	}

	protected override TDDungeonEntrustArea OnGenData(TDDungeonEntrustArea data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(22)
		{
			{ "id", 0 },
			{ "areascope", 1 },
			{ "uiperform", 2 },
			{ "heroid", 3 },
			{ "shoptimeline", 4 },
			{ "timelinegather", 5 },
			{ "shopUibackground", 6 },
			{ "shopTimelinePos", 7 },
			{ "shopTimelineRot", 8 },
			{ "shopCharacterPos", 9 },
			{ "shopCharacterRot", 10 },
			{ "heroposition", 11 },
			{ "herorotation", 12 },
			{ "uibackground", 13 },
			{ "shopvoice", 14 },
			{ "voice", 15 },
			{ "permanententranceType", 16 },
			{ "permanententrance", 17 },
			{ "uiShowTime", 18 },
			{ "uiQuitTime", 19 },
			{ "CutInType", 20 },
			{ "Unitid", 21 }
		};
	}
}
