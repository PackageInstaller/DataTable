using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFightLoseButtonsTable : TDBaseTable<TDFightLoseButtonsTable, TDFightLoseButtons, int>
{
	protected override string tableName => "fight_lose_buttons";

	protected override string fingerprint => "043e213a95fe9bb9097e07eb035483b4";

	protected override TDFightLoseButtons OnGenData(TDFightLoseButtons data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "common_jump", 1 }
		};
	}
}
