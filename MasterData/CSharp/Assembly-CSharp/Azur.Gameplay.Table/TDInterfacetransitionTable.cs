using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDInterfacetransitionTable : TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>
{
	protected override string tableName => "interfacetransition";

	protected override string fingerprint => "9190f6c05592fbe8adf3bb03c874817d";

	protected override TDInterfacetransition OnGenData(TDInterfacetransition data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "transitionResource", 1 },
			{ "openSfx", 2 },
			{ "closeSfx", 3 },
			{ "lowEndTransitionResource", 4 },
			{ "lowEndOpenSfx", 5 },
			{ "lowEndCloseSfx", 6 }
		};
	}
}
