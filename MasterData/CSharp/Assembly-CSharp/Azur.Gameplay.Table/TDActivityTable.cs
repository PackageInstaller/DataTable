using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDActivityTable : TDBaseTable<TDActivityTable, TDActivity, int>
{
	protected override string tableName => "activity";

	protected override string fingerprint => "98f24a78290c62f27bd665fd3b65709b";

	protected override TDActivity OnGenData(TDActivity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "groupOrder", 2 },
			{ "reward", 3 },
			{ "description", 4 },
			{ "para", 5 },
			{ "system", 6 },
			{ "unlockCondition", 7 },
			{ "systemJump", 8 },
			{ "finishCondition", 9 },
			{ "taskType", 10 }
		};
	}
}
