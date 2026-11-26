using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFightLoseJumpTable : TDBaseTable<TDFightLoseJumpTable, TDFightLoseJump, int>
{
	protected override string tableName => "fight_lose_jump";

	protected override string fingerprint => "bc77dbe1dcb77c12c3a412e85ed97f22";

	protected override TDFightLoseJump OnGenData(TDFightLoseJump data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "common_jump", 2 },
			{ "resource", 3 }
		};
	}
}
