using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonSceneTable : TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>
{
	protected override string tableName => "dungeon_scene";

	protected override string fingerprint => "f80cfd33b8ca72fe86b1dd19c1f39405";

	protected override void ClearExtend()
	{
	}

	protected override TDDungeonScene OnGenData(TDDungeonScene data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(15)
		{
			{ "id", 0 },
			{ "mapId", 1 },
			{ "victoryCondition", 2 },
			{ "blueprintId", 3 },
			{ "serverBlueprintId", 4 },
			{ "param", 5 },
			{ "stringParam", 6 },
			{ "listIntParam", 7 },
			{ "intParam", 8 },
			{ "boolParam", 9 },
			{ "collisionType", 10 },
			{ "challengeGroup", 11 },
			{ "extraParam", 12 },
			{ "trialsId", 13 },
			{ "enemyWaveSource", 14 }
		};
	}
}
