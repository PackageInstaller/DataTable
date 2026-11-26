using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDStargiftTable : TDBaseTable<TDStargiftTable, TDStargift, int>
{
	protected override string tableName => "stargift";

	protected override string fingerprint => "cbe0fb06682ed592497d788d38dc3228";

	protected override TDStargift OnGenData(TDStargift data, int rowOffset)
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
			{ "career", 2 },
			{ "heroId", 3 },
			{ "rarity", 4 },
			{ "attribute", 5 },
			{ "texture", 6 },
			{ "classicon", 7 },
			{ "note", 8 }
		};
	}
}
