using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueNpcTable : TDBaseTable<TDRogueNpcTable, TDRogueNpc, int>
{
	protected override string tableName => "rogue_npc";

	protected override string fingerprint => "a313742d4c6018465e549d4a1ea09194";

	protected override TDRogueNpc OnGenData(TDRogueNpc data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "Id", 0 },
			{ "unitId", 1 },
			{ "npctype", 2 },
			{ "eventGroup", 3 },
			{ "eventGroupNew", 4 }
		};
	}
}
