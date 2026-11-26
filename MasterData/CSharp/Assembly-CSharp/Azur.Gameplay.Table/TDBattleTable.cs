using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleTable : TDBaseTable<TDBattleTable, TDBattle, int>
{
	protected override string tableName => "battle";

	protected override string fingerprint => "3fbfad995870dfe82affc9718f18ca04";

	protected override void ClearExtend()
	{
	}

	protected override TDBattle OnGenData(TDBattle data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(17)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "battleType", 2 },
			{ "noEscape", 3 },
			{ "canRiding", 4 },
			{ "mapDataPath", 5 },
			{ "worldId", 6 },
			{ "battleZoneId", 7 },
			{ "difficultyID", 8 },
			{ "levelId", 9 },
			{ "bgm", 10 },
			{ "opening", 11 },
			{ "ending", 12 },
			{ "birthPosition", 13 },
			{ "birthRotation", 14 },
			{ "isDefaultWin", 15 },
			{ "battleFsm", 16 }
		};
	}
}
