using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelAreaLevelTable : TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>
{
	protected override string tableName => "kibo_duel_area_level";

	protected override string fingerprint => "f1eaf78e2e1c181ba98de4b2d8fab76b";

	protected override TDKiboDuelAreaLevel OnGenData(TDKiboDuelAreaLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "Id", 0 },
			{ "areaType", 1 },
			{ "name", 2 },
			{ "level", 3 },
			{ "level_num", 4 },
			{ "exp", 5 },
			{ "kiboDuelDecs", 6 },
			{ "kiboDuelSkill", 7 },
			{ "reward", 8 },
			{ "taskId", 9 }
		};
	}
}
