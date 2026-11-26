using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public sealed class TaskStoryBattleSnapshot
{
	public bool HasBattleRelation { get; }

	public int MainTaskBattleOwnerTaskId { get; }

	private TaskStoryBattleSnapshot(bool hasBattleRelation, int mainTaskBattleOwnerTaskId)
	{
		HasBattleRelation = hasBattleRelation;
		MainTaskBattleOwnerTaskId = mainTaskBattleOwnerTaskId;
	}

	public static TaskStoryBattleSnapshot Capture()
	{
		List<FightSetInfo> list = BattleManager.relationGraph?.GetMyPlayerEnemyList();
		bool hasBattleRelation = list != null && list.Count > 0;
		int mainTaskBattleOwnerTaskId = GetMainTaskBattleOwnerTaskId(list);
		return new TaskStoryBattleSnapshot(hasBattleRelation, mainTaskBattleOwnerTaskId);
	}

	private static int GetMainTaskBattleOwnerTaskId(List<FightSetInfo> enemyList)
	{
		if (enemyList == null)
		{
			return 0;
		}
		for (int i = 0; i < enemyList.Count; i++)
		{
			if (enemyList.get_Item(i).BattleRelationSetType != EBattleRelationSetType.EnemyGroup)
			{
				continue;
			}
			EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr?.GetEnemyGroupUnit(enemyList.get_Item(i).UUID);
			if (enemyGroupUnit != null && enemyGroupUnit.belongTaskId > 0)
			{
				TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(enemyGroupUnit.belongTaskId);
				if (data != null && data.type == 1)
				{
					return enemyGroupUnit.belongTaskId;
				}
			}
		}
		return 0;
	}
}
