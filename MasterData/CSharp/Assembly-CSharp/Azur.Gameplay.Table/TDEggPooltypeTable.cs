using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEggPooltypeTable : TDBaseTable<TDEggPooltypeTable, TDEggPooltype, int>
{
	protected override string tableName => "egg_pooltype";

	protected override string fingerprint => "34cfb56fc92b8b98ef491981766e7fc7";

	protected override TDEggPooltype OnGenData(TDEggPooltype data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "poolTypeProb", 1 }
		};
	}
}
