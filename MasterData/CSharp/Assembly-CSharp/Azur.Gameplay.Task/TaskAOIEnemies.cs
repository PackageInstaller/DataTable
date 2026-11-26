using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.Task;

public class TaskAOIEnemies : TaskAOIObject
{
	private bool m_isCreated;

	private int m_enemyGroupId;

	private bool m_isVisible = true;

	private TaskEnemiesGroup dataGroup;

	private List<int> m_VisibleEnemies = new List<int>();

	private bool Random => false;

	private TaskStore m_taskStore => StoreManager.GetStore<TaskStore>();

	public EnemyGroupUnit group { get; private set; }

	public TaskEnemiesOverrideData taskNpcData => m_BaseData as TaskEnemiesOverrideData;

	public int enemyGroupId => m_enemyGroupId;

	public override void CreateEntity()
	{
		base.CreateEntity();
		m_enemyGroupId = taskNpcData.enemiesGroupId;
		CreateObjectEntity();
	}

	public void CreateObjectEntity()
	{
		if (m_enemyGroupId > 0 && group == null)
		{
			TaskEnemiesGroup enemiesServerData = GetEnemiesServerData();
			m_VisibleEnemies.AddRange(enemiesServerData?.VisibleEnemies);
			ClassManager.Free(enemiesServerData);
			EnemyGroupCreateArgs enemyGroupCreateArgs = ClassManager.Get<EnemyGroupCreateArgs>();
			enemyGroupCreateArgs.groupID = enemyGroupId;
			enemyGroupCreateArgs.objType = FightObjType.FOTaskMonster;
			enemyGroupCreateArgs.objID = TaskDerivedIdUtility.ToLegacyIntId(taskNpcData.createNpcId);
			enemyGroupCreateArgs.position = taskNpcData.vecPos;
			enemyGroupCreateArgs.worldID = taskNpcData.sceneId;
			enemyGroupCreateArgs.corpseTime = taskNpcData.corpseTime;
			enemyGroupCreateArgs.slots = AzurWorld.EnemyGroupMgr.DataManager.GetTaskEnemyGroupSlots(taskNpcData.posAssetId);
			group = AzurWorld.EnemyGroupMgr.CreateEnemyGroupUnit(enemyGroupCreateArgs);
			ClassManager.Free(enemyGroupCreateArgs);
			if (m_VisibleEnemies == null || m_VisibleEnemies.Count <= 0)
			{
				group.FillDisplaySlot();
			}
			else
			{
				group.FillDisplaySlot(m_VisibleEnemies);
			}
		}
	}

	private TaskEnemiesGroup GetEnemiesServerData()
	{
		TaskEnemiesGroup taskEnemiesGroup = ClassManager.Get<TaskEnemiesGroup>();
		m_taskStore.GetTaskEnemiesShowEntity(taskId, taskNpcData.createNpcId, taskEnemiesGroup.VisibleEnemies);
		return taskEnemiesGroup;
	}

	public bool IsEntityCreated()
	{
		return group != null;
	}

	public override void SetShowOrHide(bool isShow)
	{
		SetGroupEntityHide(isShow);
	}

	public override void DestroyEntity()
	{
		base.DestroyEntity();
		if (group != null)
		{
			AzurWorld.EnemyGroupMgr.RemoveEnemyGroupUnit(group);
			group = null;
		}
	}

	private void SetGroupEntityHide(bool isActive)
	{
		if (group == null)
		{
			return;
		}
		for (int i = 0; i < group.MaxEnemyCount; i++)
		{
			EntityHandle entity = EntityManager.GetEntity(group.GetEntityIDByEnemyIndex(i));
			if (entity.entity is MonsterEntity)
			{
				EntityManager.SetEntityHide(entity, EEntityHideSource.TaskCreateEnemy, !isActive);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_enemyGroupId = 0;
		if (group != null)
		{
			AzurWorld.EnemyGroupMgr.RemoveEnemyGroupUnit(group, force: true);
			group = null;
		}
		m_VisibleEnemies.Clear();
	}
}
