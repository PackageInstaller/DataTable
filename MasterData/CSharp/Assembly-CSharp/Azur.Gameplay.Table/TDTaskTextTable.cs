using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskTextTable : TDBaseTable<TDTaskTextTable, TDTaskText, long>
{
	protected override string tableName => "task_text";

	protected override string fingerprint => "15b493e1b361f9827520a5f5a9da3d48";

	protected override TDTaskText OnGenData(TDTaskText data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "title", 1 },
			{ "desc", 2 },
			{ "sign", 3 },
			{ "target", 4 },
			{ "rewardShow", 5 },
			{ "reward", 6 }
		};
	}
}
