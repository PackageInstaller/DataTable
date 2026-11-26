using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWardrobeTabSecondTable : TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>
{
	protected override string tableName => "wardrobe_tab_second";

	protected override string fingerprint => "7512bea5bfaeed92bea51af29d0dca1b";

	protected override void ClearExtend()
	{
	}

	protected override TDWardrobeTabSecond OnGenData(TDWardrobeTabSecond data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "Id", 0 },
			{ "name", 1 },
			{ "icon2", 2 }
		};
	}
}
