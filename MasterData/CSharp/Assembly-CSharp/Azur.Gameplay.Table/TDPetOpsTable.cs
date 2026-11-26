using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetOpsTable : TDBaseTable<TDPetOpsTable, TDPetOps, int>
{
	protected override string tableName => "pet_ops";

	protected override string fingerprint => "81ec0df9bdd988fee8825e9b82baeb4b";

	protected override TDPetOps OnGenData(TDPetOps data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(25)
		{
			{ "id", 0 },
			{ "level", 1 },
			{ "petId", 2 },
			{ "builderRule", 3 },
			{ "petAttr", 4 },
			{ "isRelease", 5 },
			{ "starColorParam", 6 },
			{ "colorParam", 7 },
			{ "lightParam", 8 },
			{ "skillCountType", 9 },
			{ "skillCount", 10 },
			{ "talentDnaType", 11 },
			{ "talentDna", 12 },
			{ "dnaType", 13 },
			{ "dna", 14 },
			{ "skillType", 15 },
			{ "breakSkillList", 16 },
			{ "signatureSkillList", 17 },
			{ "skillList", 18 },
			{ "laborScoreType", 19 },
			{ "laborScore", 20 },
			{ "homeTalent", 21 },
			{ "mountType", 22 },
			{ "mountSpeed", 23 },
			{ "starlinkCard", 24 }
		};
	}
}
