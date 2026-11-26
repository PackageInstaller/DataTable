using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCharKiboTable : TDBaseTable<TDCharKiboTable, TDCharKibo, int>
{
	protected override string tableName => "char_kibo";

	protected override string fingerprint => "99e13b757d27574d7b9dbeaf165f9603";

	protected override TDCharKibo OnGenData(TDCharKibo data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "characterName", 1 },
			{ "getType", 2 },
			{ "unlockCondition", 3 },
			{ "unlockDesc", 4 },
			{ "unlockReward", 5 },
			{ "systemJump", 6 }
		};
	}
}
