using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAbbysLevelTable : TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>
{
	protected override string tableName => "abbys_level";

	protected override string fingerprint => "24dbb023482d8bdf5505a65b015c17c6";

	protected override TDAbbysLevel OnGenData(TDAbbysLevel data, int rowOffset)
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
			{ "condition", 2 },
			{ "uiperform", 3 },
			{ "mode", 4 },
			{ "team", 5 },
			{ "dungeonId", 6 },
			{ "star", 7 },
			{ "levelReward", 8 },
			{ "boss", 9 },
			{ "bossArtResource", 10 },
			{ "offset", 11 },
			{ "recommandAttr", 12 },
			{ "buffId", 13 },
			{ "buffGroupid", 14 },
			{ "challenge", 15 },
			{ "challengeDes", 16 }
		};
	}
}
