using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskEntitySwitchEnemyGroupCamp : TaskEntityBase
{
	private const int NeutralToEnemy = 1;

	private const int NeutralToFriendly = 2;

	public override void Execute()
	{
		base.Execute();
		TaskSwitchEnemyGroupCampData contentData = GetContentData<TaskSwitchEnemyGroupCampData>();
		if (contentData == null || contentData.enemyGroupCreateIds == null)
		{
			StepOver();
			Complate();
			return;
		}
		ECampType targetCamp = GetTargetCamp(contentData.switchType);
		bool flag = contentData.switchType == 1;
		for (int i = 0; i < contentData.enemyGroupCreateIds.Count; i++)
		{
			EnemyGroupUnit enemyGroupUnit = SwitchEnemyGroupCamp(contentData.enemyGroupCreateIds.get_Item(i), targetCamp);
			if (flag)
			{
				enemyGroupUnit?.TryEnterBattleWithAround();
			}
		}
		StepOver();
		Complate();
	}

	private ECampType GetTargetCamp(int switchType)
	{
		return switchType switch
		{
			1 => ECampType.Monster, 
			2 => ECampType.Player, 
			_ => ECampType.Monster, 
		};
	}

	private EnemyGroupUnit SwitchEnemyGroupCamp(long enemyGroupCreateId, ECampType targetCamp)
	{
		EnemyGroupUnit taskEnemyGroup = AzurWorld.TaskMgr.GetTaskEnemyGroup(m_taskId, enemyGroupCreateId);
		if (taskEnemyGroup == null)
		{
			return null;
		}
		List<EnemyUnit> enemyUnitList = taskEnemyGroup.GetEnemyUnitList();
		int num = 0;
		while (enemyUnitList != null && num < enemyUnitList.Count)
		{
			if (enemyUnitList.get_Item(num)?.monsterEntity?.entity is MonsterEntity monsterEntity && monsterEntity.data.campType == ECampType.Nature)
			{
				monsterEntity.data.SetCampType(targetCamp);
			}
			num++;
		}
		return taskEnemyGroup;
	}
}
