using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeTalentTable : TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>
{
	protected override string tableName => "home_talent";

	protected override string fingerprint => "bd97caf301fcf2ee6c15482cc21339c3";

	protected override TDHomeTalent OnGenData(TDHomeTalent data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(15)
		{
			{ "talentId", 0 },
			{ "laborCapacityId", 1 },
			{ "laborTypeId", 2 },
			{ "typeIcon", 3 },
			{ "icon", 4 },
			{ "tagIcon", 5 },
			{ "talentGroupId", 6 },
			{ "talentLevel", 7 },
			{ "talentName", 8 },
			{ "talentNameShort", 9 },
			{ "buffCondition", 10 },
			{ "buffConditionLogic", 11 },
			{ "buffParams", 12 },
			{ "buffId", 13 },
			{ "talentDescription", 14 }
		};
	}
}
