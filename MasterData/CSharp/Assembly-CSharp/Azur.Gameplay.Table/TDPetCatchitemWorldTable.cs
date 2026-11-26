using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetCatchitemWorldTable : TDBaseTable<TDPetCatchitemWorldTable, TDPetCatchitemWorld, int>
{
	protected override string tableName => "pet_catchitem_world";

	protected override string fingerprint => "437ee3d3340b0a48224d1ab906655e39";

	protected override TDPetCatchitemWorld OnGenData(TDPetCatchitemWorld data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "worldDifficultyPlus", 2 },
			{ "areaPlus", 3 }
		};
	}
}
