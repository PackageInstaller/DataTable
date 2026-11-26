using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAreaTable : TDBaseTable<TDAreaTable, TDArea, int>
{
	protected override string tableName => "area";

	protected override string fingerprint => "5115f60d0c2ee7e3488cb29afbc02fd7";

	protected override void ClearExtend()
	{
	}

	public static TDArea GetAreaTableBySceneId(int sceneId)
	{
		foreach (KeyValuePair<int, TDArea> item in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
		{
			if (sceneId == item.Value.sceneId)
			{
				return item.Value;
			}
		}
		return default;
	}

	public static TDArea GetAreaTableByWoldAreaId(int worldAreaId)
	{
		foreach (KeyValuePair<int, TDArea> item in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
		{
			if (worldAreaId == item.Value.worldAreaId)
			{
				return item.Value;
			}
		}
		return default;
	}

	protected override TDArea OnGenData(TDArea data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(20)
		{
			{ "areaId", 0 },
			{ "sortID", 1 },
			{ "areaName", 2 },
			{ "icon", 3 },
			{ "iconKiboDuelArea", 4 },
			{ "areaKiboDuelBg", 5 },
			{ "unlockCondition", 6 },
			{ "coordinate", 7 },
			{ "mapExpand", 8 },
			{ "jumpCoordinate", 9 },
			{ "worldAreaId", 10 },
			{ "sceneId", 11 },
			{ "domainDesc", 12 },
			{ "isShowName", 13 },
			{ "exploreMap", 14 },
			{ "manyKiboTag", 15 },
			{ "manyKiboNameOutLine", 16 },
			{ "manyKiboCellBg", 17 },
			{ "manyKiboInfoBg", 18 },
			{ "kiboArea", 19 }
		};
	}
}
