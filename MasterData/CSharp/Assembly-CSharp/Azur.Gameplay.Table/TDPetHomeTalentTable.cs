using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetHomeTalentTable : TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>
{
	protected override string tableName => "pet_home_talent";

	protected override string fingerprint => "84e07698eb0e2a83bd9801b5ed36a24d";

	protected override void ClearExtend()
	{
	}

	protected override TDPetHomeTalent OnGenData(TDPetHomeTalent data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(19)
		{
			{ "id", 0 },
			{ "sizeType", 1 },
			{ "laborType", 2 },
			{ "laborScoreLimit", 3 },
			{ "laborScoreUpperLimit", 4 },
			{ "talentGroupId", 5 },
			{ "croplandTalentRadius", 6 },
			{ "homeSkillList", 7 },
			{ "homeNormalSkillList", 8 },
			{ "homePetRestSkill", 9 },
			{ "homePetRunSkill", 10 },
			{ "farmProducts", 11 },
			{ "satietyScore", 12 },
			{ "waterSpeed", 13 },
			{ "feedSpeed", 14 },
			{ "moveSpeed", 15 },
			{ "isRecommend", 16 },
			{ "technologyExp", 17 },
			{ "farm_exp", 18 }
		};
	}
}
