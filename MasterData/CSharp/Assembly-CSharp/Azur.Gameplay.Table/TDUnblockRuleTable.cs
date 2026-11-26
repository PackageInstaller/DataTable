using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDUnblockRuleTable : TDBaseTable<TDUnblockRuleTable, TDUnblockRule, int>
{
	protected override string tableName => "unblock_rule";

	protected override string fingerprint => "1afacdb00bbe6e7a8e05373c87f24fe6";

	protected override TDUnblockRule OnGenData(TDUnblockRule data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "spawnerID", 1 },
			{ "spawnerType", 2 }
		};
	}
}
