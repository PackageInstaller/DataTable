using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPhotographGroupTable : TDBaseTable<TDPhotographGroupTable, TDPhotographGroup, int>
{
	protected override string tableName => "photograph_group";

	protected override string fingerprint => "3181d31e77076bd0d22398c3c6eb2415";

	protected override TDPhotographGroup OnGenData(TDPhotographGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "show", 2 },
			{ "type", 3 },
			{ "tabIcon", 4 },
			{ "order", 5 }
		};
	}
}
