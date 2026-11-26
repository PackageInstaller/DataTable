using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskCreateBattleUnitControl : TaskBaseCommonControl
{
	private enum EStatus
	{
		Init,
		Start,
		End
	}

	private EStatus m_status;

	private List<int> m_Enemies = new List<int>();

	public int taskId => m_taskId;

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		m_status = EStatus.Init;
	}

	public override void UpdateObject()
	{
		base.UpdateObject();
		if (m_status == EStatus.Init)
		{
			if (CheckStateIsAlive())
			{
				m_status = EStatus.Start;
				DoControlStart();
			}
			else if (CheckStateIsFinished())
			{
				m_status = EStatus.End;
			}
		}
		else if (m_status == EStatus.Start && !CheckStateIsAlive())
		{
			m_status = EStatus.End;
			DoControlEnd();
		}
	}

	public override bool CheckStateIsAlive()
	{
		TaskCreateBattleUnitDataController taskCreateBattleUnitDataController = TryGetControllerData<TaskCreateBattleUnitDataController>();
		if (taskCreateBattleUnitDataController == null || taskCreateBattleUnitDataController.enemiesDatas == null)
		{
			return false;
		}
		return base.CheckStateIsAlive();
	}

	public override void OnReset()
	{
		base.OnReset();
		ResetObject();
	}

	public override void ResetObject()
	{
		m_Enemies.Clear();
	}

	public override bool IsCanDelete()
	{
		return m_status == EStatus.End;
	}

	public bool TryGetEnemyGroup(int taskId, long createNpcId, out EnemyGroupUnit enemyGroup)
	{
		enemyGroup = null;
		if (taskId != m_taskId)
		{
			return false;
		}
		enemyGroup = (m_TaskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(taskId, createNpcId) as TaskEnemiesObject)?.group;
		return enemyGroup != null;
	}

	private void DoControlStart()
	{
		TaskCreateBattleUnitDataController taskCreateBattleUnitDataController = TryGetControllerData<TaskCreateBattleUnitDataController>();
		TaskObjectControlHandler baseHandle = m_TaskCore.GetBaseHandle<TaskObjectControlHandler>();
		foreach (TaskEnemiesOverrideData enemiesData in taskCreateBattleUnitDataController.enemiesDatas)
		{
			baseHandle.CreateTaskNpc(enemiesData, m_taskId);
		}
	}

	private void DoControlEnd()
	{
		TaskCreateBattleUnitDataController taskCreateBattleUnitDataController = TryGetControllerData<TaskCreateBattleUnitDataController>();
		TaskObjectControlHandler baseHandle = m_TaskCore.GetBaseHandle<TaskObjectControlHandler>();
		foreach (TaskEnemiesOverrideData enemiesData in taskCreateBattleUnitDataController.enemiesDatas)
		{
			baseHandle.RemoveTaskNpc(enemiesData, m_taskId);
		}
		m_Enemies.Clear();
	}
}
