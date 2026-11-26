using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelTaskTable : TDBaseTable<TDKiboDuelTaskTable, TDKiboDuelTask, int>
{
	protected override string tableName => "kibo_duel_task";

	protected override string fingerprint => "c22b35f5baa709868dd79ccd593773d0";

	protected override TDKiboDuelTask OnGenData(TDKiboDuelTask data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "task", 1 },
			{ "completionTimes", 2 }
		};
	}
}
