using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskBlockTable : TDBaseTable<TDTaskBlockTable, TDTaskBlock, int>
{
	protected override string tableName => "task_block";

	protected override string fingerprint => "b52becc42224d0ac298cd9f0e1c274fd";

	protected override TDTaskBlock OnGenData(TDTaskBlock data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "block_system", 1 }
		};
	}
}
