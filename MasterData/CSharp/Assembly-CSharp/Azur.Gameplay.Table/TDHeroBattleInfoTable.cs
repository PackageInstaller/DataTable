using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroBattleInfoTable : TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>
{
	protected override string tableName => "hero_battle_info";

	protected override string fingerprint => "12fc6382384b3408475d7962d2700b33";

	protected override TDHeroBattleInfo OnGenData(TDHeroBattleInfo data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "attackSkill", 1 },
			{ "skillList", 2 },
			{ "aerialSkillList", 3 },
			{ "_LimitEvade", 4 },
			{ "passiveSkillList", 5 },
			{ "homeSkillList", 6 },
			{ "backupSkillList", 7 },
			{ "skillBytesPath", 8 },
			{ "lifeskillDesc", 9 },
			{ "weaponType", 10 },
			{ "weaponDefault", 11 },
			{ "skillSystem", 12 }
		};
	}
}
