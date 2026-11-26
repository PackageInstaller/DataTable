using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDClothingTabTable : TDBaseTable<TDClothingTabTable, TDClothingTab, int>
{
	protected override string tableName => "clothing_tab";

	protected override string fingerprint => "5cf44a0f2ab7bb3cba2d96a6071a4d0a";

	protected override TDClothingTab OnGenData(TDClothingTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "typeId", 1 },
			{ "name", 2 },
			{ "icon", 3 },
			{ "iconSelected", 4 }
		};
	}
}
