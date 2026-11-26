using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFightProhibitTable : TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>
{
	protected override string tableName => "fight_prohibit";

	protected override string fingerprint => "b2b4fb167e5a98a9ed5ff6581600a3a8";

	protected override TDFightProhibit OnGenData(TDFightProhibit data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "words", 1 }
		};
	}
}
