using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRouletteTabTable : TDBaseTable<TDRouletteTabTable, TDRouletteTab, int>
{
	protected override string tableName => "roulette_tab";

	protected override string fingerprint => "8ffcbe93e6a98b087ae22b6720daf96a";

	protected override TDRouletteTab OnGenData(TDRouletteTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "type", 2 },
			{ "icon", 3 }
		};
	}
}
