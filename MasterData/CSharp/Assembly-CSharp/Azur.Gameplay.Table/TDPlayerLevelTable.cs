using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPlayerLevelTable : TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>
{
	protected override string tableName => "player_level";

	protected override string fingerprint => "88a90bbb349d3c3bb9f29adeadd7e33f";

	protected override void ClearExtend()
	{
	}

	protected override TDPlayerLevel OnGenData(TDPlayerLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "exp", 1 },
			{ "stamina", 2 },
			{ "reward", 3 }
		};
	}
}
