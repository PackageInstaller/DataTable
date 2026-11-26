using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldBattleZoneTable : TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>
{
	protected override string tableName => "world_battle_zone";

	protected override string fingerprint => "b79262cc8e39ac8da8c2d74b6cf2bd94";

	protected override TDWorldBattleZone OnGenData(TDWorldBattleZone data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "sceneId", 1 },
			{ "sceneAreaId", 2 },
			{ "battleId", 3 },
			{ "centerPos", 4 },
			{ "boxRadius", 5 },
			{ "boxHeight", 6 },
			{ "hideRadius", 7 },
			{ "bgm", 8 },
			{ "zoneType", 9 },
			{ "areaLevelCollectId", 10 }
		};
	}
}
