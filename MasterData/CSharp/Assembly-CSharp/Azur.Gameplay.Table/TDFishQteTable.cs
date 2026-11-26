using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFishQteTable : TDBaseTable<TDFishQteTable, TDFishQte, int>
{
	protected override string tableName => "fish_qte";

	protected override string fingerprint => "21e9e89872ac40783f0914fd39b73184";

	protected override TDFishQte OnGenData(TDFishQte data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "teamId", 1 },
			{ "order", 2 },
			{ "coordinate", 3 },
			{ "disappear", 4 },
			{ "interval", 5 }
		};
	}
}
