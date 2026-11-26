using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAbbysBuffGroupTable : TDBaseTable<TDAbbysBuffGroupTable, TDAbbysBuffGroup, int>
{
	protected override string tableName => "abbys_buff_group";

	protected override string fingerprint => "f741fe8685e2e56f3d16cd5c39ab5c94";

	protected override TDAbbysBuffGroup OnGenData(TDAbbysBuffGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "buffList", 1 }
		};
	}
}
