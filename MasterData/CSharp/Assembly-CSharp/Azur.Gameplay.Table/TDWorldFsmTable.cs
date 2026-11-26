using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldFsmTable : TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>
{
	protected override string tableName => "world_fsm";

	protected override string fingerprint => "82a349d2e51811bc8b16351f60f82d3e";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldFsm OnGenData(TDWorldFsm data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "path", 1 },
			{ "floatParam", 2 },
			{ "stringParam", 3 },
			{ "intParam", 4 },
			{ "boolParam", 5 }
		};
	}
}
