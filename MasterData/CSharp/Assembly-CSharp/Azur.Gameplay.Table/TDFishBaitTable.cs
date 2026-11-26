using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFishBaitTable : TDBaseTable<TDFishBaitTable, TDFishBait, int>
{
	protected override string tableName => "fish_bait";

	protected override string fingerprint => "9cac888be7e32156a5f06badf30f165b";

	protected override TDFishBait OnGenData(TDFishBait data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "fishRodName", 1 },
			{ "rarity", 2 },
			{ "iconMain", 3 }
		};
	}
}
