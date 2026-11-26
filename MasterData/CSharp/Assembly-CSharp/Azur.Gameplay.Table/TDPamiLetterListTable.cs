using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPamiLetterListTable : TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>
{
	protected override string tableName => "pami_letter_list";

	protected override string fingerprint => "a770e2ad046d9036e1f8006383f1411d";

	protected override void ClearExtend()
	{
	}

	protected override TDPamiLetterList OnGenData(TDPamiLetterList data, int rowOffset)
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
			{ "type", 2 },
			{ "order", 3 },
			{ "condition", 4 },
			{ "param", 5 },
			{ "time", 6 },
			{ "title", 7 },
			{ "firstId", 8 },
			{ "taskId", 9 },
			{ "disappear", 10 }
		};
	}
}
