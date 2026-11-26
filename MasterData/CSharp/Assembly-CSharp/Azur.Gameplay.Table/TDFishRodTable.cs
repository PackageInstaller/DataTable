using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFishRodTable : TDBaseTable<TDFishRodTable, TDFishRod, int>
{
	protected override string tableName => "fish_rod";

	protected override string fingerprint => "1265bd8a6b8ec97bcce82e724fb19631";

	protected override TDFishRod OnGenData(TDFishRod data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "fishRodName", 1 },
			{ "rarity", 2 },
			{ "description", 3 },
			{ "strengthNum", 4 },
			{ "buff", 5 },
			{ "buffInfo", 6 },
			{ "weaponId", 7 },
			{ "fishRodMod", 8 },
			{ "iconMain", 9 }
		};
	}
}
