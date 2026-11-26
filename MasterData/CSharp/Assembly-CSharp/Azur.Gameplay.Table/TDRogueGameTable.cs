using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueGameTable : TDBaseTable<TDRogueGameTable, TDRogueGame, int>
{
	protected override string tableName => "rogue_game";

	protected override string fingerprint => "bd41adb1befc9415644f55c486b30856";

	protected override TDRogueGame OnGenData(TDRogueGame data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "title", 1 },
			{ "type", 2 },
			{ "value", 3 },
			{ "_miscellaneous", 4 }
		};
	}
}
