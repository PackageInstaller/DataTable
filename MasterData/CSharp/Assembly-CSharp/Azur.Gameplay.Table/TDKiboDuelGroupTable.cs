using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelGroupTable : TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>
{
	protected override string tableName => "kibo_duel_group";

	protected override string fingerprint => "00d11b90bd4d8b08b3f00a74e6468b88";

	protected override TDKiboDuelGroup OnGenData(TDKiboDuelGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "chapterID", 1 },
			{ "levelName", 2 },
			{ "levelNpc", 3 },
			{ "dec", 4 },
			{ "levelNum", 5 },
			{ "offset", 6 },
			{ "nextLevel", 7 },
			{ "stamina", 8 },
			{ "unlockCondition", 9 }
		};
	}
}
