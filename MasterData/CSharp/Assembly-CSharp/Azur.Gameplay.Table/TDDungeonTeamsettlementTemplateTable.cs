using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonTeamsettlementTemplateTable : TDBaseTable<TDDungeonTeamsettlementTemplateTable, TDDungeonTeamsettlementTemplate, int>
{
	protected override string tableName => "dungeon_teamsettlement_template";

	protected override string fingerprint => "85efd79e43eb2e199404dd4cbedc8a0b";

	protected override TDDungeonTeamsettlementTemplate OnGenData(TDDungeonTeamsettlementTemplate data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "sceneID", 1 },
			{ "pos1", 2 },
			{ "pos2", 3 },
			{ "pos3", 4 },
			{ "rot1", 5 },
			{ "rot2", 6 },
			{ "rot3", 7 }
		};
	}
}
