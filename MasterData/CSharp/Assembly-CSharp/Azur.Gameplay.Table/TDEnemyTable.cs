using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEnemyTable : TDBaseTable<TDEnemyTable, TDEnemy, int>
{
	protected override string tableName => "enemy";

	protected override string fingerprint => "94b5aac8ab8cfaa2b2aaa63cdf6bfaa6";

	protected override TDEnemy OnGenData(TDEnemy data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(39)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "unitId", 3 },
			{ "attackSkill", 4 },
			{ "skillList", 5 },
			{ "passiveSkillList", 6 },
			{ "backupSkillList", 7 },
			{ "skillBytesPath", 8 },
			{ "changeSkillList", 9 },
			{ "enemyType", 10 },
			{ "element", 11 },
			{ "hpBarType", 12 },
			{ "hpIndex", 13 },
			{ "hpBarWeakness", 14 },
			{ "breakPoint", 15 },
			{ "kinsAtkPoint", 16 },
			{ "kinsHitTime", 17 },
			{ "diminishingReturns", 18 },
			{ "knisAttackDistance", 19 },
			{ "hpBarName", 20 },
			{ "bossItemNum", 21 },
			{ "propertyId", 22 },
			{ "isUsable", 23 },
			{ "avatarTexture", 24 },
			{ "collisionType", 25 },
			{ "worldCollisionType", 26 },
			{ "petId", 27 },
			{ "petCategory", 28 },
			{ "catchCameraParam", 29 },
			{ "worldPropertyId", 30 },
			{ "moveType", 31 },
			{ "defaultMoveType", 32 },
			{ "gameplayTag", 33 },
			{ "weaponOverride", 34 },
			{ "weaponDefault", 35 },
			{ "AlertExpression", 36 },
			{ "catchHp", 37 },
			{ "switchControlRemoveElements", 38 }
		};
	}
}
