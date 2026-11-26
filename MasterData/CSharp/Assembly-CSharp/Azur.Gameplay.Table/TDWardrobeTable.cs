using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWardrobeTable : TDBaseTable<TDWardrobeTable, TDWardrobe, int>
{
	protected override string tableName => "wardrobe";

	protected override string fingerprint => "b9f9ca3effae6ec5b6fb9a50553ffa06";

	protected override void ClearExtend()
	{
	}

	protected override TDWardrobe OnGenData(TDWardrobe data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "name", 1 }
		};
	}
}
