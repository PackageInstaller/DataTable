using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattlePassTaskTable : TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>
{
	protected override string tableName => "battle_pass_task";

	protected override string fingerprint => "582ca5d196b80d38b8c33e23a9cdef54";

	protected override TDBattlePassTask OnGenData(TDBattlePassTask data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "teamId", 1 },
			{ "type", 2 },
			{ "desc", 3 },
			{ "param", 4 },
			{ "condition", 5 },
			{ "exp", 6 },
			{ "showCondition", 7 },
			{ "showTime", 8 },
			{ "endTime", 9 },
			{ "commonJump", 10 }
		};
	}
}
