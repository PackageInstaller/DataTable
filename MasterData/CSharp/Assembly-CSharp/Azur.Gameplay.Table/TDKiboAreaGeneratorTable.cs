using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboAreaGeneratorTable : TDBaseTable<TDKiboAreaGeneratorTable, TDKiboAreaGenerator, int>
{
	protected override string tableName => "kibo_area_generator";

	protected override string fingerprint => "d88d835890ca31cf20c4086323b76b38";

	protected override TDKiboAreaGenerator OnGenData(TDKiboAreaGenerator data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "timelimit", 1 },
			{ "ruleIdSet", 2 },
			{ "selectedCount", 3 }
		};
	}
}
