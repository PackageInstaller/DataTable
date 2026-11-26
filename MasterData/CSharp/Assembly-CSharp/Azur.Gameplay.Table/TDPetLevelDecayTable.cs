using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetLevelDecayTable : TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>
{
	protected override string tableName => "pet_level_decay";

	protected override string fingerprint => "9801f6b3c2b78f9e3c3fdce50b26004c";

	protected override void ClearExtend()
	{
	}

	protected override TDPetLevelDecay OnGenData(TDPetLevelDecay data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "lvDif", 1 },
			{ "normalSkillFail", 2 },
			{ "normalAttriDown", 3 },
			{ "eliteSkillFail", 4 },
			{ "eliteAttriDown", 5 },
			{ "bossSkillFail", 6 },
			{ "bossAttriDown", 7 },
			{ "normalCatchDeacy", 8 },
			{ "elitelCatchDeacy", 9 },
			{ "bossCatchDeacy", 10 }
		};
	}
}
