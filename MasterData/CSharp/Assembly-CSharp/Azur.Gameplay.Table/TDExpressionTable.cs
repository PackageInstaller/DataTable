using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDExpressionTable : TDBaseTable<TDExpressionTable, TDExpression, int>
{
	protected override string tableName => "expression";

	protected override string fingerprint => "9ff5e53e1f34b5993ff125a59e08cdc7";

	protected override TDExpression OnGenData(TDExpression data, int rowOffset)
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
			{ "exprnName", 2 },
			{ "texture", 3 }
		};
	}
}
