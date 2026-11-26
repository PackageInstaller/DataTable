using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonCrisiscrusadeSurpriseTable : TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>
{
	private Dictionary<int, List<int>> s_SceneListDict;

	protected override string tableName => "dungeon_crisiscrusade_surprise";

	protected override string fingerprint => "0939890c078de808bc5a182cd5bf3c80";

	public static void TryGetCurSceneList(int mapId, List<int> list)
	{
		TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().TryInit();
		if (list == null)
		{
			return;
		}
		list.Clear();
		if (!TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().s_SceneListDict.TryGetValue(mapId, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			list.Add(item);
		}
	}

	private void TryInit()
	{
		if (s_SceneListDict != null)
		{
			return;
		}
		EnsureDataParsed();
		s_SceneListDict = new Dictionary<int, List<int>>();
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			TDDungeonCrisiscrusadeSurprise value = tableEnumerator.Current.Value;
			int id = value.id;
			int worldMapID = value.worldMapID;
			if (!s_SceneListDict.TryGetValue(worldMapID, out var value2))
			{
				value2 = new List<int>();
				s_SceneListDict.set_Item(worldMapID, value2);
			}
			if (!value2.Contains(id))
			{
				value2.Add(id);
			}
		}
	}

	protected override void ClearExtend()
	{
		s_SceneListDict = null;
	}

	protected override TDDungeonCrisiscrusadeSurprise OnGenData(TDDungeonCrisiscrusadeSurprise data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "cdgroupid", 1 },
			{ "cdtime", 2 },
			{ "conditionID", 3 },
			{ "conditionID2", 4 },
			{ "probability", 5 },
			{ "worldMapID", 6 },
			{ "zone_center", 7 },
			{ "zone_rang", 8 },
			{ "randomlevel", 9 },
			{ "duration", 10 }
		};
	}
}
