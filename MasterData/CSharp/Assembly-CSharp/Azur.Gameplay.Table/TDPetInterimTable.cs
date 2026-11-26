using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetInterimTable : TDBaseTable<TDPetInterimTable, TDPetInterim, int>
{
	protected override string tableName => "pet_interim";

	protected override string fingerprint => "d8910addcda9348035d79076fc73987e";

	protected override void ClearExtend()
	{
	}

	protected override TDPetInterim OnGenData(TDPetInterim data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(15)
		{
			{ "id", 0 },
			{ "petId", 1 },
			{ "name", 2 },
			{ "petLevel", 3 },
			{ "signatureSkillList", 4 },
			{ "skillList", 5 },
			{ "fPropertyskillList", 6 },
			{ "breakskillList", 7 },
			{ "fixedSkillList", 8 },
			{ "dnaList", 9 },
			{ "petGrade", 10 },
			{ "param", 11 },
			{ "homeTalent", 12 },
			{ "feature", 13 },
			{ "speed", 14 }
		};
	}
}
