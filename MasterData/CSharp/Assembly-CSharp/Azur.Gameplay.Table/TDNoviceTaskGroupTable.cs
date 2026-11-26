using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNoviceTaskGroupTable : TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>
{
	protected override string tableName => "novice_task_group";

	protected override string fingerprint => "19b4d2b88ef82ac8fd77c623deef287c";

	protected override TDNoviceTaskGroup OnGenData(TDNoviceTaskGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "canAcceptEarly", 2 },
			{ "unlockContidion", 3 },
			{ "lockTips", 4 },
			{ "exId", 5 },
			{ "name", 6 },
			{ "desc", 7 },
			{ "reward", 8 }
		};
	}
}
