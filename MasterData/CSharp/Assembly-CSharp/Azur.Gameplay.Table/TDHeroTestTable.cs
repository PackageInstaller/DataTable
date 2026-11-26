using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroTestTable : TDBaseTable<TDHeroTestTable, TDHeroTest, int>
{
	protected override string tableName => "hero_test";

	protected override string fingerprint => "68135495e8b2ee002f05970083c0c221";

	protected override TDHeroTest OnGenData(TDHeroTest data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(18)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "rarity", 2 },
			{ "groups", 3 },
			{ "cost", 4 },
			{ "position", 5 },
			{ "unitId", 6 },
			{ "attackSkill", 7 },
			{ "levelUpType", 8 },
			{ "skillList", 9 },
			{ "passiveSkillList", 10 },
			{ "backupSkillList", 11 },
			{ "skillBytesPath", 12 },
			{ "weaponType", 13 },
			{ "weaponDefault", 14 },
			{ "skillSystem", 15 },
			{ "dec", 16 },
			{ "propertyId", 17 }
		};
	}
}
