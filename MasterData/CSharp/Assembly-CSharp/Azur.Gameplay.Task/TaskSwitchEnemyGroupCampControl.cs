using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskSwitchEnemyGroupCampControl : TaskBaseCommonControl
{
	private const int NatureToEnemy = 1;

	private const int NatureToFriendly = 2;

	private const int MaxRetryCount = 30;

	private int m_RetryCount;

	private bool m_HasExecuted;

	private TaskSwitchEnemyGroupCampDataController ControllerData => TryGetControllerData<TaskSwitchEnemyGroupCampDataController>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		m_RetryCount = 0;
		m_HasExecuted = false;
	}

	public override void UpdateObject()
	{
		base.UpdateObject();
		if (!CheckStateIsAlive())
		{
			m_RetryCount = 0;
			m_HasExecuted = false;
			return;
		}
		TaskSwitchEnemyGroupCampDataController controllerData = ControllerData;
		bool flag = true;
		for (int i = 0; i < controllerData.enemyGroupCreateIds.Count; i++)
		{
			if (AzurWorld.TaskMgr.GetTaskEnemyGroup(m_taskId, controllerData.enemyGroupCreateIds.get_Item(i)) == null)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			m_RetryCount = 0;
			m_HasExecuted = false;
		}
		else
		{
			if (m_HasExecuted && IsTargetCampApplied())
			{
				return;
			}
			m_HasExecuted = false;
			if (TrySwitchEnemyGroupCamp())
			{
				m_RetryCount = 0;
				m_HasExecuted = true;
				return;
			}
			m_RetryCount++;
			if (m_RetryCount >= 30)
			{
				m_HasExecuted = true;
			}
		}
	}

	private bool IsTargetCampApplied()
	{
		TaskSwitchEnemyGroupCampDataController controllerData = ControllerData;
		if (controllerData == null)
		{
			return false;
		}
		ECampType targetCamp = GetTargetCamp(controllerData.switchType);
		for (int i = 0; i < controllerData.enemyGroupCreateIds.Count; i++)
		{
			EnemyGroupUnit taskEnemyGroup = AzurWorld.TaskMgr.GetTaskEnemyGroup(m_taskId, controllerData.enemyGroupCreateIds.get_Item(i));
			if (taskEnemyGroup == null || !taskEnemyGroup.HasRuntimeCampType || taskEnemyGroup.CampType != targetCamp)
			{
				return false;
			}
			List<EnemyUnit> enemyUnitList = taskEnemyGroup.GetEnemyUnitList();
			int num = 0;
			while (enemyUnitList != null && num < enemyUnitList.Count)
			{
				MonsterEntity monsterEntity = enemyUnitList.get_Item(num)?.monsterEntity?.entity as MonsterEntity;
				if (monsterEntity?.data != null && monsterEntity.data.campType != targetCamp)
				{
					return false;
				}
				num++;
			}
		}
		return true;
	}

	public override void ResetObject()
	{
		m_RetryCount = 0;
		m_HasExecuted = false;
		base.ResetObject();
	}

	public override bool CheckStateIsAlive()
	{
		TaskSwitchEnemyGroupCampDataController controllerData = ControllerData;
		if (controllerData == null || controllerData.enemyGroupCreateIds == null || controllerData.enemyGroupCreateIds.Count <= 0)
		{
			return false;
		}
		return base.CheckStateIsAlive();
	}

	public override bool IsCanDelete()
	{
		return CheckStateIsFinished();
	}

	private bool TrySwitchEnemyGroupCamp()
	{
		TaskSwitchEnemyGroupCampDataController controllerData = ControllerData;
		if (controllerData == null)
		{
			return true;
		}
		ECampType targetCamp = GetTargetCamp(controllerData.switchType);
		bool flag = controllerData.switchType == 1;
		bool result = true;
		for (int i = 0; i < controllerData.enemyGroupCreateIds.Count; i++)
		{
			EnemyGroupUnit taskEnemyGroup = AzurWorld.TaskMgr.GetTaskEnemyGroup(m_taskId, controllerData.enemyGroupCreateIds.get_Item(i));
			if (taskEnemyGroup == null)
			{
				result = false;
				continue;
			}
			taskEnemyGroup.SetRuntimeCampType(targetCamp);
			if (flag)
			{
				taskEnemyGroup.TryEnterBattleWithAround();
			}
		}
		return result;
	}

	private ECampType GetTargetCamp(int switchType)
	{
		switch (switchType)
		{
		case 1:
			return ECampType.Monster;
		case 2:
			return ECampType.Player;
		default:
			MJLog.LogError("[TaskExec][SwitchEnemyGroupCampControl] 未知切换类型 switchType:{0}", switchType, ELogModule.Task);
			return ECampType.Monster;
		}
	}
}
