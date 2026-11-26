using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDExploreLevelTable : TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>
{
	private Dictionary<int, List<TDExploreLevel>> mapData = new Dictionary<int, List<TDExploreLevel>>();

	protected override string tableName => "explore_level";

	protected override string fingerprint => "8a29b98d768ebd2ec571026362ba2957";

	protected override void ClearExtend()
	{
		mapData.Clear();
	}

	protected override void CompleteRowAdd(TDExploreLevel tdData)
	{
		if (!mapData.TryGetValue(tdData.regionid, out var value))
		{
			mapData.set_Item(tdData.regionid, value = new List<TDExploreLevel>());
		}
		if (!value.Contains(tdData))
		{
			value.Add(tdData);
		}
	}

	public static List<TDExploreLevel> GetExploreRewardTplByMapId(int mapId, int? level = null)
	{
		TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>.GetInstance().mapData.TryGetValue(mapId, out var value) || value == null || value.Count == 0)
		{
			return new List<TDExploreLevel>();
		}
		if (level.HasValue)
		{
			List<TDExploreLevel> list = new List<TDExploreLevel>(value.Count);
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).lv == level.Value)
				{
					list.Add(value.get_Item(i));
				}
			}
			return list;
		}
		return value;
	}

	public static TDExploreLevel? GetExploreRewardByMapIdAndLevel(int mapId, int level)
	{
		List<TDExploreLevel> exploreRewardTplByMapId = GetExploreRewardTplByMapId(mapId, level);
		if (exploreRewardTplByMapId.Count <= 0)
		{
			return null;
		}
		return exploreRewardTplByMapId.get_Item(0);
	}

	protected override TDExploreLevel OnGenData(TDExploreLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "regionid", 1 },
			{ "lv", 2 },
			{ "ExploreLevel", 3 },
			{ "exp", 4 },
			{ "reward", 5 },
			{ "ifFly", 6 }
		};
	}
}
