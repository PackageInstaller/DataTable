using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonTeamsettlementActionTable : TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>
{
	protected override string tableName => "dungeon_teamsettlement_action";

	protected override string fingerprint => "d4502570405f581c0bd5449759a4c589";

	protected override TDDungeonTeamsettlementAction OnGenData(TDDungeonTeamsettlementAction data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(55)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "englishName", 2 },
			{ "isCollect", 3 },
			{ "favor", 4 },
			{ "rarity", 5 },
			{ "groups", 6 },
			{ "cost", 7 },
			{ "position", 8 },
			{ "battleTag", 9 },
			{ "element", 10 },
			{ "subElement", 11 },
			{ "kiboId", 12 },
			{ "unitId", 13 },
			{ "voice", 14 },
			{ "uiCharging", 15 },
			{ "uiChargingParam", 16 },
			{ "attackSkill", 17 },
			{ "levelUpType", 18 },
			{ "skillList", 19 },
			{ "aerialSkillList", 20 },
			{ "passiveSkillList", 21 },
			{ "homeSkillList", 22 },
			{ "backupSkillList", 23 },
			{ "skillBytesPath", 24 },
			{ "lifeskillDesc", 25 },
			{ "weaponType", 26 },
			{ "weaponDefault", 27 },
			{ "skillSystem", 28 },
			{ "dec", 29 },
			{ "propertyId", 30 },
			{ "leaveBehaviorId", 31 },
			{ "isUsable", 32 },
			{ "mainElementld", 33 },
			{ "collisionType", 34 },
			{ "swimParam", 35 },
			{ "nestCoopTeam", 36 },
			{ "nestCoopTeamAction", 37 },
			{ "partyMain", 38 },
			{ "partyMainAction", 39 },
			{ "kiboDuelAvatar", 40 },
			{ "kiboDuelInfo", 41 },
			{ "kiboDuelEnemyInfo", 42 },
			{ "kiboDuelFormation", 43 },
			{ "GiftLookat", 44 },
			{ "GiftInfo", 45 },
			{ "GiftAction", 46 },
			{ "fishAction", 47 },
			{ "cutStoneParam", 48 },
			{ "cutTreeParam", 49 },
			{ "playercard_dress", 50 },
			{ "enterSkillOffset", 51 },
			{ "commonAction", 52 },
			{ "mvpAction", 53 },
			{ "camPre", 54 }
		};
	}
}
