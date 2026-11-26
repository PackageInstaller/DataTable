using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldEnemyGroupRandomTable : TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>
{
	protected override string tableName => "world_enemy_group_random";

	protected override string fingerprint => "eb01806320027bef93a24b0e554523a4";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldEnemyGroupRandom OnGenData(TDWorldEnemyGroupRandom data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "enemyGroupRandom", 1 },
			{ "commonCondition", 2 },
			{ "conditionCompleteEnemyGroup", 3 },
			{ "slotTemplateGuid", 4 },
			{ "slotNum", 5 }
		};
	}
}
