using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonJumpTable : TDBaseTable<TDCommonJumpTable, TDCommonJump, int>
{
	protected override string tableName => "common_jump";

	protected override string fingerprint => "005d2c9593edb72ca878e82a5a180593";

	protected override TDCommonJump OnGenData(TDCommonJump data, int rowOffset)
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
			{ "condition", 2 },
			{ "page", 3 },
			{ "param", 4 },
			{ "text", 5 },
			{ "main", 6 },
			{ "lockTips", 7 },
			{ "bavTreePath", 8 }
		};
	}
}
