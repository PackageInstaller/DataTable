using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWardrobeTabTable : TDBaseTable<TDWardrobeTabTable, TDWardrobeTab, int>
{
	protected override string tableName => "wardrobe_tab";

	protected override string fingerprint => "3da770308d012a62771c644576f28d78";

	protected override void ClearExtend()
	{
	}

	protected override TDWardrobeTab OnGenData(TDWardrobeTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name2", 1 },
			{ "icon1", 2 }
		};
	}
}
