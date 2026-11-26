using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDetailsTable : TDBaseTable<TDDetailsTable, TDDetails, int>
{
	protected override string tableName => "details";

	protected override string fingerprint => "0113b7ee49e23f2ef6cf4aa7a662616f";

	protected override TDDetails OnGenData(TDDetails data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "page", 1 },
			{ "tab", 2 }
		};
	}
}
