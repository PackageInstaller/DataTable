using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameActivityLevelgroupTable : TDBaseTable<TDGameActivityLevelgroupTable, TDGameActivityLevelgroup, int>
{
	protected override string tableName => "game_activity_levelgroup";

	protected override string fingerprint => "275bdfcbdd2dcd7be81e107ee035dd55";

	protected override TDGameActivityLevelgroup OnGenData(TDGameActivityLevelgroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "showpet", 2 },
			{ "xmove", 3 },
			{ "yturn", 4 },
			{ "difficultybadge", 5 },
			{ "sortId", 6 },
			{ "introduce", 7 },
			{ "rewardshow", 8 }
		};
	}
}
