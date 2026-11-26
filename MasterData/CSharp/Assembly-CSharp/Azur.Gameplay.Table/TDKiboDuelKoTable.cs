using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelKoTable : TDBaseTable<TDKiboDuelKoTable, TDKiboDuelKo, int>
{
	protected override string tableName => "kibo_duel_ko";

	protected override string fingerprint => "7ed4517ca49c2e21c8d09876e7faf801";

	protected override TDKiboDuelKo OnGenData(TDKiboDuelKo data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "desc", 1 }
		};
	}
}
