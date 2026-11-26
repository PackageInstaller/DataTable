using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFunctionGroupTable : TDBaseTable<TDFunctionGroupTable, TDFunctionGroup, int>
{
	protected override string tableName => "function_group";

	protected override string fingerprint => "93124fc5bbe51ab32f9e2b2ad6d060b6";

	protected override TDFunctionGroup OnGenData(TDFunctionGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "groupID", 0 },
			{ "functionIds", 1 }
		};
	}
}
