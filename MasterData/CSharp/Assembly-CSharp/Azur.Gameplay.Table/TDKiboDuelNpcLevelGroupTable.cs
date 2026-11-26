using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelNpcLevelGroupTable : TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>
{
	protected override string tableName => "kibo_duel_npc_level_group";

	protected override string fingerprint => "3d7b74bb28c0f7e60610dcb62326646b";

	protected override TDKiboDuelNpcLevelGroup OnGenData(TDKiboDuelNpcLevelGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "levelGroup", 1 },
			{ "npcHeadIcon", 2 },
			{ "kiboDuelNpc", 3 },
			{ "area", 4 },
			{ "npcTitle", 5 }
		};
	}
}
