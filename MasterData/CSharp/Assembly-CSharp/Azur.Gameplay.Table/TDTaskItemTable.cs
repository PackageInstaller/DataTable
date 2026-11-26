using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskItemTable : TDBaseTable<TDTaskItemTable, TDTaskItem, int>
{
	protected override string tableName => "task_item";

	protected override string fingerprint => "39e176e601652c7c5401ba3315bd8550";

	protected override TDTaskItem OnGenData(TDTaskItem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(15)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "specialDesc", 3 },
			{ "icon", 4 },
			{ "rarity", 5 },
			{ "inBag", 6 },
			{ "tag", 7 },
			{ "maxNum", 8 },
			{ "stackNum", 9 },
			{ "existType", 10 },
			{ "existNum", 11 },
			{ "useType", 12 },
			{ "bagType", 13 },
			{ "canUse", 14 }
		};
	}
}
