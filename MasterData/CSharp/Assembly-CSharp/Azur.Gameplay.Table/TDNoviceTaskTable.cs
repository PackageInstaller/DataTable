using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNoviceTaskTable : TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>
{
	protected override string tableName => "novice_task";

	protected override string fingerprint => "c28a40f2efb988def81b1bd1381d316e";

	protected override TDNoviceTask OnGenData(TDNoviceTask data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "orderId", 2 },
			{ "title", 3 },
			{ "desc", 4 },
			{ "reward", 5 },
			{ "rewardShow", 6 },
			{ "param", 7 },
			{ "finishCondition", 8 },
			{ "systemJump", 9 }
		};
	}
}
