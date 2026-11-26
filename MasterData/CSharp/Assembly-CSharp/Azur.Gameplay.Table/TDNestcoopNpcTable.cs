using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNestcoopNpcTable : TDBaseTable<TDNestcoopNpcTable, TDNestcoopNpc, int>
{
	protected override string tableName => "nestcoop_npc";

	protected override string fingerprint => "4ea6adbaa1d58df41c6870c927383e38";

	protected override TDNestcoopNpc OnGenData(TDNestcoopNpc data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "heroID", 1 },
			{ "condition", 2 },
			{ "playercard_dress_id", 3 },
			{ "starlinkCardParam", 4 }
		};
	}
}
