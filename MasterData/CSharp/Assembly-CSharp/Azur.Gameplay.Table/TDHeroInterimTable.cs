using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroInterimTable : TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>
{
	protected override string tableName => "hero_interim";

	protected override string fingerprint => "d07c09fb677fbadba7669b0f2c6e585a";

	protected override TDHeroInterim OnGenData(TDHeroInterim data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "level", 1 },
			{ "rank", 2 },
			{ "talentrune", 3 },
			{ "skilllevel", 4 },
			{ "heroType", 5 },
			{ "heroId", 6 },
			{ "name", 7 },
			{ "starLevel", 8 },
			{ "gradeLevel", 9 },
			{ "soulessence", 10 },
			{ "accessorySet", 11 }
		};
	}
}
