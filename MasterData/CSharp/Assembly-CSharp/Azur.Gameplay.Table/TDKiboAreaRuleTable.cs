using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboAreaRuleTable : TDBaseTable<TDKiboAreaRuleTable, TDKiboAreaRule, int>
{
	protected override string tableName => "kibo_area_rule";

	protected override string fingerprint => "9a5e069b1d401c2c573889c6887e93fa";

	protected override TDKiboAreaRule OnGenData(TDKiboAreaRule data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "kiboAreaId", 1 },
			{ "mainKiboId", 2 },
			{ "mainKiboProbKey", 3 },
			{ "itemId", 4 },
			{ "duration", 5 }
		};
	}
}
