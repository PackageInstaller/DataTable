using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldEnemyGroupTable : TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>
{
	protected override string tableName => "world_enemy_group";

	protected override string fingerprint => "8e024a72d733f624ce0f3dd3abb688ae";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldEnemyGroup OnGenData(TDWorldEnemyGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(32)
		{
			{ "id", 0 },
			{ "enemyList", 1 },
			{ "enemyAI", 2 },
			{ "worldFsm", 3 },
			{ "enemyGroupAI", 4 },
			{ "appearCondition", 5 },
			{ "displayCount", 6 },
			{ "fillDisplayType", 7 },
			{ "settleType", 8 },
			{ "noEscape", 9 },
			{ "canRiding", 10 },
			{ "changeableBattleRadius", 11 },
			{ "enterBattleRange", 12 },
			{ "battleRadius", 13 },
			{ "battleStartTimeline", 14 },
			{ "battleEndTimeline", 15 },
			{ "battleFsmType", 16 },
			{ "timeLimit", 17 },
			{ "worldPropertyList", 18 },
			{ "canForceKill", 19 },
			{ "defaultMoveTypeList", 20 },
			{ "groupType", 21 },
			{ "domainRange", 22 },
			{ "campType", 23 },
			{ "deathBorthpos", 24 },
			{ "enemyGroupType", 25 },
			{ "maxInstanceLimit", 26 },
			{ "battleInBgmEvent", 27 },
			{ "battleOutBgmEvent", 28 },
			{ "slotTemplateGuid", 29 },
			{ "slotNum", 30 },
			{ "disableAutoHeal", 31 }
		};
	}
}
